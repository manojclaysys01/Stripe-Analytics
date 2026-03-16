using StripeAnalytics.Application.Interfaces;

namespace StripeAnalytics.Application.Interfaces
{
    public interface IStripeEventHandlerFactory
    {
        IStripeEventHandler GetHandler(string eventType);
    }
}
