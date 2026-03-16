using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using StripeAnalytics.Application.Interfaces;
using StripeAnalytics.Domain.Entities;
using StripeAnalytics.Domain.Interfaces;
using StripeAnalytics.Infrastructure.Data;

namespace StripeAnalytics.Infrastructure.BackgroundServices
{
    public class StripeEventProcessor : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<StripeEventProcessor> _logger;

        public StripeEventProcessor(IServiceProvider serviceProvider, ILogger<StripeEventProcessor> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Stripe Event Processor is starting.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ProcessEventsAsync(stoppingToken);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error occurred while processing Stripe events.");
                }

                await Task.Delay(TimeSpan.FromSeconds(5), stoppingToken);
            }

            _logger.LogInformation("Stripe Event Processor is stopping.");
        }

        private async Task ProcessEventsAsync(CancellationToken stoppingToken)
        {
            using (var scope = _serviceProvider.CreateScope())
            {
                var eventRepo = scope.ServiceProvider.GetRequiredService<IRepository<StripeEvent>>();
                var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                var handlerFactory = scope.ServiceProvider.GetRequiredService<IStripeEventHandlerFactory>();

                // Get unprocessed events
                var unprocessedEvents = await eventRepo.FindAsync(e => !e.Processed);
                var sortedEvents = unprocessedEvents.OrderBy(e => e.ReceivedAt).ToList();

                foreach (var evt in sortedEvents)
                {
                    if (stoppingToken.IsCancellationRequested) break;

                    var dbContext = scope.ServiceProvider.GetRequiredService<StripeAnalyticsDbContext>();
                    using var transaction = await dbContext.Database.BeginTransactionAsync(stoppingToken);
                    var sw = System.Diagnostics.Stopwatch.StartNew();

                    try
                    {
                        var handler = handlerFactory.GetHandler(evt.Type ?? "unknown");
                        await handler.HandleAsync(evt);

                        evt.Processed = true;
                        await unitOfWork.CompleteAsync(stoppingToken);
                        
                        await transaction.CommitAsync(stoppingToken);
                        sw.Stop();
                        _logger.LogInformation("Metric: EVENT_PROCESSING_TIME | EventId: {EventId} | Type: {Type} | Status: Success | Duration: {Duration}ms", 
                            evt.EventId, evt.Type, sw.ElapsedMilliseconds);
                    }
                    catch (Exception ex)
                    {
                        sw.Stop();
                        await transaction.RollbackAsync(stoppingToken);
                        _logger.LogError(ex, "Metric: EVENT_PROCESSING_TIME | EventId: {EventId} | Type: {Type} | Status: Failed | Duration: {Duration}ms", 
                            evt.EventId, evt.Type, sw.ElapsedMilliseconds);
                    }
                }
            }
        }
    }
}
