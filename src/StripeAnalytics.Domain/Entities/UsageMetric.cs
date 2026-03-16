using StripeAnalytics.Domain.Interfaces;

namespace StripeAnalytics.Domain.Entities
{
    public class UsageMetric : IMultiTenantEntity
    {
        public Guid UsageId { get; set; } = Guid.NewGuid();
        public Guid OrganizationId { get; set; }
        public string MetricType { get; set; } = string.Empty;
        public int MetricValue { get; set; }
        public DateTime RecordedAt { get; set; } = DateTime.UtcNow;

        // Navigation property
        public Organization Organization { get; set; } = null!;
    }
}
