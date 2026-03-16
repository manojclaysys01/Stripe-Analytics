using StripeAnalytics.Domain.Interfaces;
using System;

namespace StripeAnalytics.Domain.Entities
{
    public class AuditLog : IMultiTenantEntity
    {
        public Guid AuditId { get; set; } = Guid.NewGuid();
        public Guid OrganizationId { get; set; }
        public Guid? UserId { get; set; }
        public string Action { get; set; } = string.Empty;
        public string EntityName { get; set; } = string.Empty;
        public string EntityId { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
        public string? Metadata { get; set; } // JSON string

        public Organization? Organization { get; set; }
        public User? User { get; set; }
    }
}
