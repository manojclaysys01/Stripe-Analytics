using System;
using System.Threading.Tasks;

namespace StripeAnalytics.Application.Interfaces
{
    public interface IUsageTrackingService
    {
        Task TrackUsageAsync(Guid organizationId, string metricType, int value = 1);
    }
}
