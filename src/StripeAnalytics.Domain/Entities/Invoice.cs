using System;
using System.Collections.Generic;

namespace StripeAnalytics.Domain.Entities
{
    public class Invoice
    {
        public string InvoiceId { get; set; } = string.Empty;
        public string? SubscriptionId { get; set; }
        public long? AmountDue { get; set; }
        public long? AmountPaid { get; set; }
        public string? Currency { get; set; }
        public string? Status { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public DateTime? PaidDate { get; set; }

        public Subscription? Subscription { get; set; }
        public ICollection<Payment> Payments { get; set; } = new List<Payment>();
    }
}
