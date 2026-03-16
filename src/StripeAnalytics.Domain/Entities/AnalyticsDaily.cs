using StripeAnalytics.Domain.Interfaces;

namespace StripeAnalytics.Domain.Entities
{
    public class AnalyticsDaily : IMultiTenantEntity
    {
        public Guid AnalyticsId { get; set; } = Guid.NewGuid();
        public Guid OrganizationId { get; set; }
        public DateTime Date { get; set; }
        public int NewSubscriptions { get; set; } = 0;
        public int CanceledSubscriptions { get; set; } = 0;
        public long MRR { get; set; } = 0;
        public long ARR { get; set; } = 0;
        public long Revenue { get; set; } = 0;
        public decimal? ChurnRate { get; set; }

        public Organization? Organization { get; set; }
    }
}
