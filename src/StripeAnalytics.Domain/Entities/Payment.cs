using System;

namespace StripeAnalytics.Domain.Entities
{
    public class Payment
    {
        public Guid PaymentId { get; set; } = Guid.NewGuid();
        public string? InvoiceId { get; set; }
        public string? StripePaymentIntentId { get; set; }
        public long? Amount { get; set; }
        public string? Currency { get; set; }
        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        public Invoice? Invoice { get; set; }
    }
}
