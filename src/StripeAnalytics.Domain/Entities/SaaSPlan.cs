using System;
using System.Collections.Generic;

namespace StripeAnalytics.Domain.Entities
{
    public class SaaSPlan
    {
        public Guid PlanId { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public string? StripePriceId { get; set; }
        public decimal PriceMonthly { get; set; }
        public int MaxStripeAccounts { get; set; }
        public int MaxUsers { get; set; }
        public int AnalyticsHistoryDays { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<OrganizationSubscription> OrganizationSubscriptions { get; set; } = new List<OrganizationSubscription>();
    }
}
