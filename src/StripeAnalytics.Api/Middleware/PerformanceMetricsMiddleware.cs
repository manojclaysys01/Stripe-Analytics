using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;
using System.Diagnostics;
using System.Threading.Tasks;

namespace StripeAnalytics.Api.Middleware
{
    public class PerformanceMetricsMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<PerformanceMetricsMiddleware> _logger;

        public PerformanceMetricsMiddleware(RequestDelegate next, ILogger<PerformanceMetricsMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var sw = Stopwatch.StartNew();
            
            await _next(context);
            
            sw.Stop();
            
            if (context.Request.Path.StartsWithSegments("/api"))
            {
                var responseTime = sw.ElapsedMilliseconds;
                var path = context.Request.Path;
                var method = context.Request.Method;
                var statusCode = context.Response.StatusCode;

                _logger.LogInformation("Metric: API_RESPONSE_TIME | Method: {Method} | Path: {Path} | Status: {Status} | Duration: {Duration}ms", 
                    method, path, statusCode, responseTime);
            }
        }
    }
}
