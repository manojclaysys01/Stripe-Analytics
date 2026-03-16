using System;
using System.Collections.Generic;

namespace StripeAnalytics.Domain.Entities
{
    public class StripeProduct
    {
        public string StripeProductId { get; set; } = string.Empty;
        public Guid OrganizationId { get; set; }
        public string? Name { get; set; }
        public string? Description { get; set; }
        public bool Active { get; set; } = true;

        public Organization? Organization { get; set; }
        public ICollection<StripePrice> Prices { get; set; } = new List<StripePrice>();
    }
}
