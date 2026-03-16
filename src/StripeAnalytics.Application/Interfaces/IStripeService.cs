using System;
using System.Threading.Tasks;

namespace StripeAnalytics.Application.Interfaces
{
    public interface IStripeService
    {
        // OAuth
        string GetConnectUrl(Guid organizationId);
        Task ProcessConnectCallbackAsync(string code, Guid organizationId);

        // Webhooks
        Task HandleWebhookEventAsync(string eventPayload, string signature);
        
        // Sync
        Task SyncAccountDataAsync(Guid organizationId);
    }
}
