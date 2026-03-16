using System;

namespace StripeAnalytics.Domain.Interfaces
{
    public interface IMultiTenantEntity
    {
        Guid OrganizationId { get; set; }
    }
}
