using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;
using StripeAnalytics.Domain.Entities;
using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace StripeAnalytics.Infrastructure.Data
{
    public class DatabaseSeedService : IHostedService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<DatabaseSeedService> _logger;

        public DatabaseSeedService(IServiceProvider serviceProvider, ILogger<DatabaseSeedService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        public async Task StartAsync(CancellationToken cancellationToken)
        {
            using var scope = _serviceProvider.CreateScope();
            var context = scope.ServiceProvider.GetRequiredService<StripeAnalyticsDbContext>();

            try
            {
                var canConnect = await context.Database.CanConnectAsync(cancellationToken);
                if (canConnect)
                {
                    await context.Database.MigrateAsync(cancellationToken);
                    
                    if (!await context.SaaSPlans.AnyAsync(cancellationToken))
                    {
                        // Seeding is mostly handled by EF Core HasData in DbContext.
                        // However, if manual logic is required, it can reside here.
                        _logger.LogInformation("Database seeded via EF Core HasData or manual operations.");
                    }
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "An error occurred while migrating or seeding the database.");
            }
        }

        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;
    }
}
