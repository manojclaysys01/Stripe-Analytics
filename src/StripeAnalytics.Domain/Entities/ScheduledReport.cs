using System;
using System.ComponentModel.DataAnnotations;
using StripeAnalytics.Domain.Interfaces;

namespace StripeAnalytics.Domain.Entities
{
    public class ScheduledReport : IMultiTenantEntity
    {
        [Key]
        public Guid ReportId { get; set; } = Guid.NewGuid();
        
        [Required]
        public Guid OrganizationId { get; set; }
        
        [Required]
        [MaxLength(100)]
        public string ReportType { get; set; } = string.Empty; // MRR summary, Revenue summary, etc.
        
        [Required]
        [MaxLength(50)]
        public string Frequency { get; set; } = string.Empty; // Daily, Weekly, Monthly
        
        [Required]
        public string EmailRecipients { get; set; } = string.Empty; // Semicolon separated
        
        public DateTime? LastSent { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Organization Organization { get; set; } = null!;
    }
}
