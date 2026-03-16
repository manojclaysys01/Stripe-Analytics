using System.Threading.Tasks;
using StripeAnalytics.Domain.Entities;

namespace StripeAnalytics.Application.Interfaces
{
    public interface IStripeEventHandler
    {
        Task HandleAsync(StripeEvent stripeEvent);
    }
}
