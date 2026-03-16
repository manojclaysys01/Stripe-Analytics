using System;
using Microsoft.Extensions.DependencyInjection;
using StripeAnalytics.Application.Interfaces;
using StripeAnalytics.Application.Services.StripeHandlers;

namespace StripeAnalytics.Application.Services
{
    public class StripeEventHandlerFactory : IStripeEventHandlerFactory
    {
        private readonly IServiceProvider _serviceProvider;

        public StripeEventHandlerFactory(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public IStripeEventHandler GetHandler(string eventType)
        {
            // For SaaS billing events, we use our own handler
            if (eventType.StartsWith("checkout.session") || 
                (eventType.StartsWith("customer.subscription") && !eventType.Contains("sync")))
            {
                // In a real app, you'd check if evt.Account is null
                return _serviceProvider.GetRequiredService<SaaSBillingEventHandler>();
            }

            return eventType switch
            {
                "customer.created" or "customer.updated" => _serviceProvider.GetRequiredService<CustomerEventHandler>(),
                "product.created" or "product.updated" or "product.deleted" => _serviceProvider.GetRequiredService<ProductEventHandler>(),
                "price.created" or "price.updated" => _serviceProvider.GetRequiredService<PriceEventHandler>(),
                "customer.subscription.created" or "customer.subscription.updated" or "customer.subscription.deleted" => _serviceProvider.GetRequiredService<SubscriptionEventHandler>(),
                "invoice.created" or "invoice.payment_succeeded" or "invoice.payment_failed" => _serviceProvider.GetRequiredService<InvoiceEventHandler>(),
                _ => _serviceProvider.GetRequiredService<DefaultStripeEventHandler>(),
            };
        }
    }
}
