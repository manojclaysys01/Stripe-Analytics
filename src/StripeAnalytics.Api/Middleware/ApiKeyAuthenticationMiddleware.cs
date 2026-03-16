using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using StripeAnalytics.Application.Interfaces;
using StripeAnalytics.Domain.Interfaces;
using System.Linq;
using System.Threading.Tasks;

namespace StripeAnalytics.Api.Middleware
{
    public class ApiKeyAuthenticationMiddleware
    {
        private readonly RequestDelegate _next;
        private const string APIKEYNAME = "X-API-KEY";

        public ApiKeyAuthenticationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            if (!context.Request.Headers.TryGetValue(APIKEYNAME, out var extractedApiKey))
            {
                await _next(context);
                return;
            }

            var apiKeyRepo = context.RequestServices.GetRequiredService<IRepository<StripeAnalytics.Domain.Entities.ApiKey>>();
            
            var apiKey = (await apiKeyRepo.FindAsync(k => k.KeyValue == extractedApiKey.ToString() && k.IsActive)).FirstOrDefault();

            if (apiKey == null)
            {
                context.Response.StatusCode = 401;
                await context.Response.WriteAsync("Invalid API Key");
                return;
            }

            // Set the tenant ID for the request
            var tenantService = context.RequestServices.GetRequiredService<ITenantService>();
            tenantService.SetTenant(apiKey.OrganizationId);

            await _next(context);
        }
    }
}
