using System.Threading.Tasks;
using StripeAnalytics.Application.Interfaces;
using StripeAnalytics.Domain.Entities;

namespace StripeAnalytics.Application.Services.StripeHandlers
{
    public class DefaultStripeEventHandler : IStripeEventHandler
    {
        public Task HandleAsync(StripeEvent stripeEvent)
        {
            // Do nothing for unknown events
            return Task.CompletedTask;
        }
    }
}
