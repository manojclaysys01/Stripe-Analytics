using System;
using System.Threading.Tasks;

namespace StripeAnalytics.Application.Interfaces
{
    public interface IAnalyticsMetricsService
    {
        Task CalculateDailyMetricsAsync(Guid organizationId, DateTime date);
        Task RecalculateHistoricalMetricsAsync(Guid organizationId);
    }
}
