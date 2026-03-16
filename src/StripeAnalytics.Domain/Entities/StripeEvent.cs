using System;

namespace StripeAnalytics.Domain.Entities
{
    public class StripeEvent
    {
        public string EventId { get; set; } = string.Empty;
        public string? Type { get; set; }
        public string? Payload { get; set; }
        public DateTime ReceivedAt { get; set; } = DateTime.UtcNow;
        public bool Processed { get; set; } = false;
    }
}
