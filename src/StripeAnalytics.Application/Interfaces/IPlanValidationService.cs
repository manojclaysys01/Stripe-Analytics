using System;
using System.Threading.Tasks;

namespace StripeAnalytics.Application.Interfaces
{
    public interface IPlanValidationService
    {
        Task<bool> CanConnectStripeAccountAsync(Guid organizationId);
        Task<bool> CanAddUserAsync(Guid organizationId);
        Task<int> GetAllowedAnalyticsHistoryDaysAsync(Guid organizationId);
    }
}
