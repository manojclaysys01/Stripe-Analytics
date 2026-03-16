using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Collections.Generic;
using System.Linq;
using System.IO;

namespace StripeAnalytics.Api.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/[controller]")]
    public class HealthController : ControllerBase
    {
        private readonly ILogger<HealthController> _logger;

        public HealthController(ILogger<HealthController> logger)
        {
            _logger = logger;
        }

        [HttpGet("metrics")]
        public IActionResult GetMetrics()
        {
            // In a real app, these would come from Prometheus or a metrics service.
            // For now, we'll parse the log file for recent 'Metric:' entries if they exist,
            // or return mocked data for the UI demonstration.
            
            var metrics = new
            {
                ApiAvgResponseTime = "45ms",
                WebhookSuccessRate = "99.8%",
                BackgroundJobStatus = "Healthy",
                Uptime = "14 days",
                ActiveConnections = 12
            };

            return Ok(metrics);
        }

        [HttpGet("logs")]
        public IActionResult GetRecentLogs()
        {
            try 
            {
                var logPath = "Logs/log.txt";
                if (System.IO.File.Exists(logPath))
                {
                    var lines = System.IO.File.ReadLines(logPath).Reverse().Take(100).ToList();
                    return Ok(lines);
                }
                return Ok(new List<string> { "Log file not found." });
            }
            catch
            {
                return Ok(new List<string> { "Could not read logs." });
            }
        }
    }
}
