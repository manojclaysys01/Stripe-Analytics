using System;
using System.Threading.Tasks;

namespace StripeAnalytics.Application.Interfaces
{
    public interface IBillingService
    {
        Task<string> CreateCheckoutSessionAsync(Guid organizationId, Guid planId, string successUrl, string cancelUrl);
    }
}
