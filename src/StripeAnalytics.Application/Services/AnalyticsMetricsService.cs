using System;
using System.Linq;
using System.Threading.Tasks;
using StripeAnalytics.Application.Interfaces;
using StripeAnalytics.Domain.Entities;
using StripeAnalytics.Domain.Interfaces;

namespace StripeAnalytics.Application.Services
{
    public class AnalyticsMetricsService : IAnalyticsMetricsService
    {
        private readonly IRepository<Subscription> _subscriptionRepo;
        private readonly IRepository<Invoice> _invoiceRepo;
        private readonly IRepository<AnalyticsDaily> _analyticsRepo;
        private readonly IUnitOfWork _unitOfWork;

        public AnalyticsMetricsService(
            IRepository<Subscription> subscriptionRepo,
            IRepository<Invoice> invoiceRepo,
            IRepository<AnalyticsDaily> analyticsRepo,
            IUnitOfWork unitOfWork)
        {
            _subscriptionRepo = subscriptionRepo;
            _invoiceRepo = invoiceRepo;
            _analyticsRepo = analyticsRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task CalculateDailyMetricsAsync(Guid organizationId, DateTime date)
        {
            var dayStart = date.Date;
            var dayEnd = dayStart.AddDays(1).AddTicks(-1);

            // 1. Get Active Subscriptions for MRR/ARR
            var subscriptions = await _subscriptionRepo.FindAsync(s => 
                s.Customer != null && s.Customer.OrganizationId == organizationId &&
                (s.Status == "active" || s.Status == "trailing"));

            long totalMrr = 0;
            foreach (var sub in subscriptions)
            {
                if (sub.Price == null) continue;

                long monthlyValue = sub.Price.UnitAmount.GetValueOrDefault();
                if (sub.Price.RecurringInterval == "year")
                {
                    monthlyValue /= 12;
                }
                totalMrr += monthlyValue;
            }

            // 2. New & Canceled Subscriptions
            var newSubs = await _subscriptionRepo.FindAsync(s =>
                s.Customer != null && s.Customer.OrganizationId == organizationId &&
                s.CreatedAt >= dayStart && s.CreatedAt <= dayEnd);

            // For simplicity, assuming a field DeletedAt or Status == "canceled" updated on day
            // In a real scenario, we'd check against a specific date field
            var canceledSubs = await _subscriptionRepo.FindAsync(s =>
                s.Customer != null && s.Customer.OrganizationId == organizationId &&
                s.Status == "canceled"); // We'd need a way to track WHEN it was canceled

            // 3. Revenue from Invoices
            var invoices = await _invoiceRepo.FindAsync(i =>
                i.Subscription != null && i.Subscription.Customer != null && 
                i.Subscription.Customer.OrganizationId == organizationId &&
                i.InvoiceDate >= dayStart && i.InvoiceDate <= dayEnd &&
                i.Status == "paid");

            long dailyRevenue = invoices.Sum(i => i.AmountPaid.GetValueOrDefault());

            // 4. Churn Rate Calculation
            // active_subscriptions_start_of_month
            var monthStart = new DateTime(dayStart.Year, dayStart.Month, 1);
            var activeAtStartOfOfMonth = (await _subscriptionRepo.FindAsync(s =>
                s.Customer != null && s.Customer.OrganizationId == organizationId &&
                s.CreatedAt < monthStart && (s.Status == "active" || s.Status == "trailing"))).Count();

            decimal churnRate = 0;
            if (activeAtStartOfOfMonth > 0)
            {
                churnRate = (decimal)canceledSubs.Count() / activeAtStartOfOfMonth * 100;
            }

            // 5. Persist
            var existingAnalytics = (await _analyticsRepo.FindAsync(a => 
                a.OrganizationId == organizationId && a.Date == dayStart)).FirstOrDefault();

            if (existingAnalytics == null)
            {
                existingAnalytics = new AnalyticsDaily
                {
                    OrganizationId = organizationId,
                    Date = dayStart
                };
                await _analyticsRepo.AddAsync(existingAnalytics);
            }

            existingAnalytics.MRR = totalMrr;
            existingAnalytics.ARR = totalMrr * 12;
            existingAnalytics.NewSubscriptions = newSubs.Count();
            existingAnalytics.CanceledSubscriptions = canceledSubs.Count();
            existingAnalytics.Revenue = dailyRevenue;
            existingAnalytics.ChurnRate = Math.Round(churnRate, 2);

            await _unitOfWork.CompleteAsync();
        }

        public async Task RecalculateHistoricalMetricsAsync(Guid organizationId)
        {
            // Implementation for backfilling historical data
            // For now, let's just do the last 30 days
            for (int i = 30; i >= 0; i--)
            {
                await CalculateDailyMetricsAsync(organizationId, DateTime.UtcNow.Date.AddDays(-i));
            }
        }
    }
}
