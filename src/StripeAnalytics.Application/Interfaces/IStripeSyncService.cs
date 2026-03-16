using System;
using System.Threading.Tasks;

namespace StripeAnalytics.Application.Interfaces
{
    public interface IStripeSyncService
    {
        Task SyncCustomersAsync(Guid organizationId);
        Task SyncProductsAsync(Guid organizationId);
        Task SyncPricesAsync(Guid organizationId);
        Task SyncSubscriptionsAsync(Guid organizationId);
        Task SyncInvoicesAsync(Guid organizationId);
        Task SyncAllAsync(Guid organizationId);
    }
}
