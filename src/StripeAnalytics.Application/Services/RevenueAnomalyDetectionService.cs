using Microsoft.Extensions.Logging;
using StripeAnalytics.Application.Interfaces;
using StripeAnalytics.Domain.Entities;
using StripeAnalytics.Domain.Interfaces;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace StripeAnalytics.Application.Services
{
    public class RevenueAnomalyDetectionService
    {
        private readonly IRepository<AnalyticsDaily> _analyticsRepo;
        private readonly IRepository<Organization> _orgRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly NotificationService _notificationService;
        private readonly IEmailService _emailService;
        private readonly ILogger<RevenueAnomalyDetectionService> _logger;

        public RevenueAnomalyDetectionService(
            IRepository<AnalyticsDaily> analyticsRepo,
            IRepository<Organization> orgRepo,
            IUnitOfWork unitOfWork,
            NotificationService notificationService,
            IEmailService emailService,
            ILogger<RevenueAnomalyDetectionService> logger)
        {
            _analyticsRepo = analyticsRepo;
            _orgRepo = orgRepo;
            _unitOfWork = unitOfWork;
            _notificationService = notificationService;
            _emailService = emailService;
            _logger = logger;
        }

        public async Task CheckForAnomaliesAsync(Guid organizationId)
        {
            var recentAnalytics = (await _analyticsRepo.FindAsync(a => a.OrganizationId == organizationId))
                                    .OrderByDescending(a => a.Date)
                                    .Take(14)
                                    .ToList();

            if (recentAnalytics.Count < 3) return;

            var latest = recentAnalytics[0];
            var previous = recentAnalytics[1];
            var avgRevenue = recentAnalytics.Skip(1).Average(a => a.Revenue);

            // 1. Revenue Spike/Drop (> 50% change from average)
            if (latest.Revenue > avgRevenue * 1.5)
            {
                await TriggerAnomalyAlert(organizationId, "Revenue Spike Detected", 
                    $"Significant revenue spike detected on {latest.Date:d}. Revenue: ${latest.Revenue:N2}, Avg: ${avgRevenue:N2}");
            }
            else if (latest.Revenue < avgRevenue * 0.5 && avgRevenue > 0)
            {
                await TriggerAnomalyAlert(organizationId, "Revenue Drop Detected", 
                    $"Significant revenue drop detected on {latest.Date:d}. Revenue: ${latest.Revenue:N2}, Avg: ${avgRevenue:N2}");
            }

            // 2. Churn Spike
            var avgChurn = recentAnalytics.Skip(1).Average(a => a.ChurnRate);
            if (latest.ChurnRate > avgChurn * 2 && latest.ChurnRate > 0.05m)
            {
                await TriggerAnomalyAlert(organizationId, "Churn Spike Detected", 
                    $"Significant churn rate increase on {latest.Date:d}. Churn: {latest.ChurnRate:P2}, Avg: {avgChurn:P2}");
            }
        }

        private async Task TriggerAnomalyAlert(Guid organizationId, string title, string message)
        {
            _logger.LogWarning("Anomaly detected for Org {OrgId}: {Title}", organizationId, title);

            await _notificationService.CreateNotificationAsync(organizationId, title, message);

            // Send email to organization email
            var org = await _orgRepo.GetByIdAsync(organizationId);
            if (org != null)
            {
                var emailBody = $@"
                    <div style='font-family: Arial, sans-serif; padding: 20px; border: 1px solid #e25959;'>
                        <h2 style='color: #e25959;'>{title}</h2>
                        <p>{message}</p>
                        <p>Log in to your dashboard to investigate.</p>
                        <a href='https://dashboard.stripeanalytics.com' style='display: inline-block; padding: 10px 20px; background-color: #6772e5; color: white; text-decoration: none;'>View Dashboard</a>
                    </div>";

                await _emailService.SendEmailAsync(org.Email, $"ALARM: {title}", emailBody);
            }
        }
    }
}
