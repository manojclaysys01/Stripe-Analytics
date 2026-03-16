using StripeAnalytics.Domain.Interfaces;
using System;

namespace StripeAnalytics.Domain.Entities
{
    public class ApiKey : IMultiTenantEntity
    {
        public Guid ApiKeyId { get; set; } = Guid.NewGuid();
        public Guid OrganizationId { get; set; }
        public string KeyValue { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;

        public Organization Organization { get; set; } = null!;
    }
}
