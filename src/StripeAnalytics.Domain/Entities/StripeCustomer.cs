using StripeAnalytics.Domain.Interfaces;

namespace StripeAnalytics.Domain.Entities
{
    public class StripeCustomer : IMultiTenantEntity
    {
        public string StripeCustomerId { get; set; } = string.Empty;
        public Guid OrganizationId { get; set; }
        public string? Email { get; set; }
        public string? Name { get; set; }
        public DateTime? Created { get; set; }
        public string? Currency { get; set; }

        public Organization? Organization { get; set; }
        public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
    }
}
