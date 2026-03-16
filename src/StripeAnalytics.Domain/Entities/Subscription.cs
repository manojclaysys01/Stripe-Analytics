using System;
using System.Collections.Generic;

namespace StripeAnalytics.Domain.Entities
{
    public class Subscription
    {
        public string SubscriptionId { get; set; } = string.Empty;
        public string? CustomerId { get; set; }
        public string? PriceId { get; set; }
        public string? Status { get; set; }
        public DateTime? CurrentPeriodStart { get; set; }
        public DateTime? CurrentPeriodEnd { get; set; }
        public bool CancelAtPeriodEnd { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public StripeCustomer? Customer { get; set; }
        public StripePrice? Price { get; set; }
        public ICollection<Invoice> Invoices { get; set; } = new List<Invoice>();
    }
}
