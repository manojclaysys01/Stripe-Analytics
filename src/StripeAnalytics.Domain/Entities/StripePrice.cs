using System.Collections.Generic;

namespace StripeAnalytics.Domain.Entities
{
    public class StripePrice
    {
        public string StripePriceId { get; set; } = string.Empty;
        public string ProductId { get; set; } = string.Empty;
        public long? UnitAmount { get; set; }
        public string? Currency { get; set; }
        public string? RecurringInterval { get; set; }
        public bool Active { get; set; } = true;

        public StripeProduct? Product { get; set; }
        public ICollection<Subscription> Subscriptions { get; set; } = new List<Subscription>();
    }
}
