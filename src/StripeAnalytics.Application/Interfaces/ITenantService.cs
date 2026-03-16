using System;

namespace StripeAnalytics.Application.Interfaces
{
    public interface ITenantService
    {
        Guid TenantId { get; }
        void SetTenant(Guid tenantId);
    }
}
