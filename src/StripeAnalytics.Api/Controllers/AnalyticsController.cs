using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StripeAnalytics.Application.Interfaces;
using Microsoft.Extensions.Caching.Memory;
using System;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;

namespace StripeAnalytics.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class AnalyticsController : ControllerBase
    {
        private readonly IAnalyticsService _analyticsService;
        private readonly IMemoryCache _cache;
        private readonly ITenantService _tenantService;

        public AnalyticsController(IAnalyticsService analyticsService, IMemoryCache cache, ITenantService tenantService)
        {
            _analyticsService = analyticsService;
            _cache = cache;
            _tenantService = tenantService;
        }

        private Guid GetOrganizationId() => _tenantService.TenantId;

        [HttpGet("overview")]
        public async Task<IActionResult> GetOverview()
        {
            var orgId = GetOrganizationId();
            var cacheKey = $"analytics_overview_{orgId}";

            if (!_cache.TryGetValue(cacheKey, out object overview))
            {
                overview = await _analyticsService.GetOverviewAsync(orgId);
                _cache.Set(cacheKey, overview, TimeSpan.FromMinutes(5));
            }

            return Ok(overview);
        }

        [HttpGet("mrr-history")]
        public async Task<IActionResult> GetMRRHistory()
        {
            var history = await _analyticsService.GetMrrHistoryAsync(GetOrganizationId());
            return Ok(history);
        }

        [HttpGet("revenue-history")]
        public async Task<IActionResult> GetRevenueHistory()
        {
            var history = await _analyticsService.GetRevenueHistoryAsync(GetOrganizationId());
            return Ok(history);
        }

        [HttpGet("subscription-growth")]
        public async Task<IActionResult> GetSubscriptionGrowth()
        {
            var history = await _analyticsService.GetSubscriptionGrowthAsync(GetOrganizationId());
            return Ok(history);
        }

        [HttpGet("churn")]
        public async Task<IActionResult> GetChurn()
        {
            var history = await _analyticsService.GetChurnHistoryAsync(GetOrganizationId());
            return Ok(history);
        }

        [HttpGet("mrr")]
        public async Task<IActionResult> GetMRR()
        {
            var mrr = await _analyticsService.GetMRRAsync(GetOrganizationId());
            return Ok(new { MRR = mrr });
        }

        [HttpGet("revenue")]
        public async Task<IActionResult> GetRevenue()
        {
            var revenue = await _analyticsService.GetRevenueAsync(GetOrganizationId());
            return Ok(new { Revenue = revenue });
        }

        [HttpGet("subscriptions")]
        public async Task<IActionResult> GetSubscriptions()
        {
            var subs = await _analyticsService.GetActiveSubscriptionsAsync(GetOrganizationId());
            return Ok(new { Count = subs });
        }
    }
}
