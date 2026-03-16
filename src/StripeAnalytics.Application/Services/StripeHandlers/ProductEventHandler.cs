using System;
using System.Threading.Tasks;
using Stripe;
using StripeAnalytics.Application.Interfaces;
using StripeAnalytics.Domain.Entities;
using StripeAnalytics.Domain.Interfaces;

namespace StripeAnalytics.Application.Services.StripeHandlers
{
    public class ProductEventHandler : IStripeEventHandler
    {
        public async Task HandleAsync(StripeAnalytics.Domain.Entities.StripeEvent stripeEvent)
        {
            await Task.Yield();
            // Implement product sync logic here
        }
    }
}
