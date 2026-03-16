using System.Collections.Generic;
using System.Threading.Tasks;

namespace StripeAnalytics.Application.Interfaces
{
    public interface IAdminService
    {
        Task<object> GetAllOrganizationsAsync();
        Task<object> GetAllSubscriptionsAsync();
        Task<object> GetSystemRevenueAsync();
        Task DisableOrganizationAsync(System.Guid organizationId);
    }
}
