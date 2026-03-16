using System;
using System.Collections.Generic;

namespace StripeAnalytics.Domain.Entities
{
    public class Organization
    {
        public Guid OrganizationId { get; set; } = Guid.NewGuid();
        public string Name { get; set; } = string.Empty;
        public string? StripeAccountId { get; set; }
        public string? StripeAccessToken { get; set; }
        public string? StripeRefreshToken { get; set; }
        public string? StripePublishableKey { get; set; }
        public string? StripeScope { get; set; }
        public string Email { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;

        public ICollection<User> Users { get; set; } = new List<User>();
        public ICollection<StripeCustomer> StripeCustomers { get; set; } = new List<StripeCustomer>();
        public ICollection<StripeProduct> StripeProducts { get; set; } = new List<StripeProduct>();
        public ICollection<AnalyticsDaily> AnalyticsDailies { get; set; } = new List<AnalyticsDaily>();
        public ICollection<OrganizationSubscription> OrganizationSubscriptions { get; set; } = new List<OrganizationSubscription>();
        public ICollection<UsageMetric> UsageMetrics { get; set; } = new List<UsageMetric>();
    }
}
