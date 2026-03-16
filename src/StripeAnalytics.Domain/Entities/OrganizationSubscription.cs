using StripeAnalytics.Domain.Interfaces;

namespace StripeAnalytics.Domain.Entities
{
    public class OrganizationSubscription : IMultiTenantEntity
    {
        public Guid SubscriptionId { get; set; } = Guid.NewGuid();
        public Guid OrganizationId { get; set; }
        public string? StripeSubscriptionId { get; set; }
        public Guid PlanId { get; set; }
        public string? Status { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public bool CancelAtPeriodEnd { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public Organization Organization { get; set; } = null!;
        public SaaSPlan Plan { get; set; } = null!;
    }
}
