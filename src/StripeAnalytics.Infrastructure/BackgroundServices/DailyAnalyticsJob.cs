using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StripeAnalytics.Application.Interfaces;
using StripeAnalytics.Application.Services;
using StripeAnalytics.Domain.Entities;
using StripeAnalytics.Domain.Interfaces;

namespace StripeAnalytics.Infrastructure.BackgroundServices
{
    public class DailyAnalyticsJob : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<DailyAnalyticsJob> _logger;

        public DailyAnalyticsJob(IServiceProvider serviceProvider, ILogger<DailyAnalyticsJob> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Daily Analytics Job is starting.");

            while (!stoppingToken.IsCancellationRequested)
            {
                var now = DateTime.UtcNow;
                // Run at midnight
                if (now.Hour == 0)
                {
                    try
                    {
                        await RunAnalyticsAsync(stoppingToken);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error occurred during daily analytics calculation.");
                    }
                }

                // Check every hour
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
        }

        private async Task RunAnalyticsAsync(CancellationToken stoppingToken)
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var orgRepo = scope.ServiceProvider.GetRequiredService<IRepository<Organization>>();
                var analyticsService = scope.ServiceProvider.GetRequiredService<IAnalyticsMetricsService>();
                var anomalyService = scope.ServiceProvider.GetRequiredService<RevenueAnomalyDetectionService>();

                var organizations = await orgRepo.GetAllAsync();
                foreach (var org in organizations)
                {
                    if (stoppingToken.IsCancellationRequested) break;
                    
                    _logger.LogInformation("Calculating metrics for organization: {OrgName}", org.Name);
                    await analyticsService.CalculateDailyMetricsAsync(org.OrganizationId, DateTime.UtcNow.Date.AddDays(-1));
                    
                    _logger.LogInformation("Checking for anomalies for organization: {OrgName}", org.Name);
                    await anomalyService.CheckForAnomaliesAsync(org.OrganizationId);
                }
            }
        }
    }
}
