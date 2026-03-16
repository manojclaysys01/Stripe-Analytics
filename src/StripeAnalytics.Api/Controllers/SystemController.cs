using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using StripeAnalytics.Infrastructure.Data;
using System.Linq;
using System.Threading.Tasks;
using System;

namespace StripeAnalytics.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SystemController : ControllerBase
    {
        private readonly StripeAnalyticsDbContext _dbContext;

        public SystemController(StripeAnalyticsDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        [HttpGet("database-health")]
        public async Task<IActionResult> GetDatabaseHealth()
        {
            try
            {
                var canConnect = await _dbContext.Database.CanConnectAsync();

                if (!canConnect)
                {
                    return StatusCode(503, new 
                    { 
                        Status = "Unhealthy", 
                        DatabaseConnectivity = false,
                        Message = "Cannot connect to database" 
                    });
                }

                var appliedMigrations = await _dbContext.Database.GetAppliedMigrationsAsync();
                var pendingMigrations = await _dbContext.Database.GetPendingMigrationsAsync();

                return Ok(new
                {
                    Status = pendingMigrations.Any() ? "NeedsMigration" : "Healthy",
                    DatabaseConnectivity = true,
                    MigrationStatus = new
                    {
                        TotalApplied = appliedMigrations.Count(),
                        Applied = appliedMigrations,
                        TotalPending = pendingMigrations.Count(),
                        Pending = pendingMigrations,
                        RequiresUpdate = pendingMigrations.Any()
                    }
                });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new 
                { 
                    Status = "Error", 
                    DatabaseConnectivity = false,
                    Message = ex.Message 
                });
            }
        }
    }
}
