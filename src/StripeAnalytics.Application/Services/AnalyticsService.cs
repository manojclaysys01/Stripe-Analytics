using StripeAnalytics.Application.Interfaces;
using StripeAnalytics.Domain.Entities;
using StripeAnalytics.Domain.Interfaces;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace StripeAnalytics.Application.Services
{
    public class AnalyticsService : IAnalyticsService
    {
        private readonly IRepository<Subscription> _subscriptionRepo;
        private readonly IRepository<AnalyticsDaily> _analyticsRepo;
        private readonly IUnitOfWork _unitOfWork;

        public AnalyticsService(IRepository<Subscription> subscriptionRepo, IRepository<AnalyticsDaily> analyticsRepo, IUnitOfWork unitOfWork)
        {
            _subscriptionRepo = subscriptionRepo;
            _analyticsRepo = analyticsRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task<object> GetOverviewAsync(Guid organizationId)
        {
            var latest = (await _analyticsRepo.FindAsync(a => a.OrganizationId == organizationId))
                .OrderByDescending(a => a.Date)
                .FirstOrDefault();

            if (latest == null) return new { };

            return new
            {
                MRR = latest.MRR,
                ARR = latest.ARR,
                ActiveSubscriptions = await GetActiveSubscriptionsAsync(organizationId),
                ChurnRate = latest.ChurnRate,
                TodayRevenue = latest.Revenue
            };
        }

        public async Task<object[]> GetMrrHistoryAsync(Guid organizationId)
        {
            var data = (await _analyticsRepo.FindAsync(a => a.OrganizationId == organizationId))
                .OrderBy(a => a.Date)
                .TakeLast(30)
                .Select(a => new { a.Date, a.MRR })
                .Cast<object>()
                .ToArray();
            return data;
        }

        public async Task<object[]> GetRevenueHistoryAsync(Guid organizationId)
        {
            var data = (await _analyticsRepo.FindAsync(a => a.OrganizationId == organizationId))
                .OrderBy(a => a.Date)
                .TakeLast(30)
                .Select(a => new { a.Date, a.Revenue })
                .Cast<object>()
                .ToArray();
            return data;
        }

        public async Task<object[]> GetSubscriptionGrowthAsync(Guid organizationId)
        {
            var data = (await _analyticsRepo.FindAsync(a => a.OrganizationId == organizationId))
                .OrderBy(a => a.Date)
                .TakeLast(30)
                .Select(a => new { a.Date, a.NewSubscriptions, a.CanceledSubscriptions })
                .Cast<object>()
                .ToArray();
            return data;
        }

        public async Task<object[]> GetChurnHistoryAsync(Guid organizationId)
        {
            var data = (await _analyticsRepo.FindAsync(a => a.OrganizationId == organizationId))
                .OrderBy(a => a.Date)
                .TakeLast(30)
                .Select(a => new { a.Date, a.ChurnRate })
                .Cast<object>()
                .ToArray();
            return data;
        }

        public async Task<int> GetActiveSubscriptionsAsync(Guid organizationId)
        {
            var subs = await _subscriptionRepo.FindAsync(s => s.Customer!.OrganizationId == organizationId && s.Status == "active");
            return subs.Count();
        }

        public async Task<decimal> GetChurnRateAsync(Guid organizationId)
        {
            var latest = (await _analyticsRepo.FindAsync(a => a.OrganizationId == organizationId))
                .OrderByDescending(a => a.Date)
                .FirstOrDefault();
            return latest?.ChurnRate ?? 0;
        }

        public async Task<long> GetMRRAsync(Guid organizationId)
        {
            var latest = (await _analyticsRepo.FindAsync(a => a.OrganizationId == organizationId))
                .OrderByDescending(a => a.Date)
                .FirstOrDefault();
            return latest?.MRR ?? 0;
        }

        public async Task<long> GetRevenueAsync(Guid organizationId)
        {
            var latest = (await _analyticsRepo.FindAsync(a => a.OrganizationId == organizationId))
                .OrderByDescending(a => a.Date)
                .FirstOrDefault();
            return latest?.Revenue ?? 0;
        }

        public async Task AggregateDailyAnalyticsAsync()
        {
            // Implementation for daily aggregation logic
            await Task.Yield();
        }
    }
}
