using System;
using System.Threading.Tasks;
using StripeAnalytics.Application.Interfaces;
using StripeAnalytics.Application.Services.Sync;

namespace StripeAnalytics.Application.Services
{
    public class StripeSyncService : IStripeSyncService
    {
        private readonly StripeCustomerSyncService _customerSync;
        private readonly StripeProductSyncService _productSync;
        private readonly StripePriceSyncService _priceSync;
        private readonly StripeSubscriptionSyncService _subscriptionSync;
        private readonly StripeInvoiceSyncService _invoiceSync;

        public StripeSyncService(
            StripeCustomerSyncService customerSync,
            StripeProductSyncService productSync,
            StripePriceSyncService priceSync,
            StripeSubscriptionSyncService subscriptionSync,
            StripeInvoiceSyncService invoiceSync)
        {
            _customerSync = customerSync;
            _productSync = productSync;
            _priceSync = priceSync;
            _subscriptionSync = subscriptionSync;
            _invoiceSync = invoiceSync;
        }

        public async Task SyncCustomersAsync(Guid organizationId) => await _customerSync.SyncAsync(organizationId);
        public async Task SyncProductsAsync(Guid organizationId) => await _productSync.SyncAsync(organizationId);
        public async Task SyncPricesAsync(Guid organizationId) => await _priceSync.SyncAsync(organizationId);
        public async Task SyncSubscriptionsAsync(Guid organizationId) => await _subscriptionSync.SyncAsync(organizationId);
        public async Task SyncInvoicesAsync(Guid organizationId) => await _invoiceSync.SyncAsync(organizationId);

        public async Task SyncAllAsync(Guid organizationId)
        {
            await SyncCustomersAsync(organizationId);
            await SyncProductsAsync(organizationId);
            await SyncPricesAsync(organizationId);
            await SyncSubscriptionsAsync(organizationId);
            await SyncInvoicesAsync(organizationId);
        }
    }
}
