using StripeAnalytics.Domain.Interfaces;
using System;

namespace StripeAnalytics.Domain.Entities
{
    public class Notification : IMultiTenantEntity
    {
        public Guid NotificationId { get; set; } = Guid.NewGuid();
        public Guid OrganizationId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public bool IsRead { get; set; } = false;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Organization Organization { get; set; } = null!;
    }
}
