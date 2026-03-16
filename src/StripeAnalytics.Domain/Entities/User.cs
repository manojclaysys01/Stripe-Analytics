using Microsoft.AspNetCore.Identity;
using StripeAnalytics.Domain.Interfaces;
using System;

namespace StripeAnalytics.Domain.Entities
{
    public class User : IdentityUser<Guid>, IMultiTenantEntity
    {
        public Guid OrganizationId { get; set; }
        public string? FirstName { get; set; }
        public string? LastName { get; set; }
        public string Role { get; set; } = "User";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Organization? Organization { get; set; }
    }
}
