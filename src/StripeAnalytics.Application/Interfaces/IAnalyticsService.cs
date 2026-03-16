using System;
using System.Threading.Tasks;

namespace StripeAnalytics.Application.Interfaces
{
    public interface IAnalyticsService
    {
        Task<object> GetOverviewAsync(Guid organizationId);
        Task<object[]> GetMrrHistoryAsync(Guid organizationId);
        Task<object[]> GetRevenueHistoryAsync(Guid organizationId);
        Task<object[]> GetSubscriptionGrowthAsync(Guid organizationId);
        Task<object[]> GetChurnHistoryAsync(Guid organizationId);

        Task<long> GetMRRAsync(Guid organizationId);
        Task<long> GetRevenueAsync(Guid organizationId);
        Task<int> GetActiveSubscriptionsAsync(Guid organizationId);
        Task<decimal> GetChurnRateAsync(Guid organizationId);
        Task AggregateDailyAnalyticsAsync();
    }
}
