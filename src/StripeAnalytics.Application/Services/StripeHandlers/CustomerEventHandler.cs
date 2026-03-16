using System;
using System.Threading.Tasks;
using Stripe;
using StripeAnalytics.Application.Interfaces;
using StripeAnalytics.Domain.Entities;
using StripeAnalytics.Domain.Interfaces;
using Newtonsoft.Json;

namespace StripeAnalytics.Application.Services.StripeHandlers
{
    public class CustomerEventHandler : IStripeEventHandler
    {
        private readonly IRepository<StripeCustomer> _customerRepo;
        private readonly IUnitOfWork _unitOfWork;

        public CustomerEventHandler(IRepository<StripeCustomer> customerRepo, IUnitOfWork unitOfWork)
        {
            _customerRepo = customerRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task HandleAsync(StripeAnalytics.Domain.Entities.StripeEvent stripeEvent)
        {
            var evt = EventUtility.ParseEvent(stripeEvent.Payload);
            var customer = evt.Data.Object as Customer;

            if (customer == null) return;

            // Extract organization ID from metadata if available, or depend on StripeAccountId mapping
            // For now, let's assume we can find the organization by StripeAccountId
            // But Stripe events don't usually have the StripeAccountId of the CONNECTED account in the payload unless it's a connect webhook
            // Actually, in Connect webhooks, the account ID is in the `Account` property of the event.
            
            var existingCustomer = await _customerRepo.GetByIdAsync(customer.Id);
            
            if (existingCustomer == null)
            {
                // We need the OrganizationId. If this is a connect webhook, evt.Account might be set.
                // In this implementation, we'll need to find the Organization by evt.Account.
                // For simplicity in this demo, let's assume metadata contains it or we have a way to resolve it.
            }
            else
            {
                existingCustomer.Email = customer.Email;
                existingCustomer.Name = customer.Name;
                _customerRepo.Update(existingCustomer);
            }

            await _unitOfWork.CompleteAsync();
        }
    }
}
