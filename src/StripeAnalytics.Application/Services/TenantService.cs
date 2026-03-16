using Microsoft.AspNetCore.Http;
using StripeAnalytics.Application.Interfaces;
using System;
using System.Linq;
using System.Security.Claims;

namespace StripeAnalytics.Application.Services
{
    public class TenantService : ITenantService
    {
        private readonly IHttpContextAccessor _httpContextAccessor;
        private Guid? _overriddenTenantId;

        public TenantService(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public Guid TenantId
        {
            get
            {
                if (_overriddenTenantId.HasValue) return _overriddenTenantId.Value;

                var claim = _httpContextAccessor.HttpContext?.User?.Claims.FirstOrDefault(c => c.Type == "OrganizationId");
                if (claim != null && Guid.TryParse(claim.Value, out var tenantId))
                {
                    return tenantId;
                }
                return Guid.Empty;
            }
        }

        public void SetTenant(Guid tenantId)
        {
            _overriddenTenantId = tenantId;
        }
    }
}
