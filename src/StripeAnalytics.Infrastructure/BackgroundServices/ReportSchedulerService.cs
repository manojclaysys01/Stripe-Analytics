using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StripeAnalytics.Application.Interfaces;
using StripeAnalytics.Domain.Entities;
using StripeAnalytics.Domain.Interfaces;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace StripeAnalytics.Infrastructure.BackgroundServices
{
    public class ReportSchedulerService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<ReportSchedulerService> _logger;

        public ReportSchedulerService(IServiceProvider serviceProvider, ILogger<ReportSchedulerService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Report Scheduler Service is starting.");

            while (!stoppingToken.IsCancellationRequested)
            {
                await ProcessScheduledReports();
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken); // Check every hour
            }
        }

        private async Task ProcessScheduledReports()
        {
            using var scope = _serviceProvider.CreateScope();
            var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
            var emailService = scope.ServiceProvider.GetRequiredService<IEmailService>();
            var reportGenerator = scope.ServiceProvider.GetRequiredService<StripeAnalytics.Application.Services.ReportGeneratorService>();
            
            var reportRepo = scope.ServiceProvider.GetRequiredService<IRepository<ScheduledReport>>();
            var now = DateTime.UtcNow;

            var allReports = await reportRepo.GetAllAsync();
            var pendingReports = allReports.Where(r => ShouldSendReport(r, now)).ToList();

            foreach (var report in pendingReports)
            {
                _logger.LogInformation("Generating report {ReportId} for Org {OrgId}", report.ReportId, report.OrganizationId);

                try
                {
                    var reportHtml = await reportGenerator.GenerateReportHtmlAsync(report.OrganizationId, report.ReportType);
                    var recipients = report.EmailRecipients.Split(';', StringSplitOptions.RemoveEmptyEntries);

                    foreach (var email in recipients)
                    {
                        await emailService.SendWeeklyReportEmailAsync(email.Trim(), reportHtml);
                    }

                    report.LastSent = now;
                    reportRepo.Update(report);
                    await unitOfWork.CompleteAsync();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error processing report {ReportId}", report.ReportId);
                }
            }
        }

        private bool ShouldSendReport(ScheduledReport report, DateTime now)
        {
            if (report.LastSent == null) return true;

            return report.Frequency.ToLower() switch
            {
                "daily" => (now - report.LastSent.Value).TotalDays >= 1,
                "weekly" => (now - report.LastSent.Value).TotalDays >= 7,
                "monthly" => (now - report.LastSent.Value).TotalDays >= 30,
                _ => false
            };
        }
    }
}
