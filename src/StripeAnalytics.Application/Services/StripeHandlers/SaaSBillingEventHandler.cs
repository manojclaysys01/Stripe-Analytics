using System;
using System.Threading.Tasks;
using Stripe;
using Stripe.Checkout;
using StripeSubscription = Stripe.Subscription;
using StripeAnalytics.Application.Interfaces;
using StripeAnalytics.Domain.Entities;
using StripeAnalytics.Domain.Interfaces;
using System.Linq;

namespace StripeAnalytics.Application.Services.StripeHandlers
{
    public class SaaSBillingEventHandler : IStripeEventHandler
    {
        private readonly IRepository<OrganizationSubscription> _subRepo;
        private readonly IRepository<SaaSPlan> _planRepo;
        private readonly IUnitOfWork _unitOfWork;

        public SaaSBillingEventHandler(
            IRepository<OrganizationSubscription> subRepo,
            IRepository<SaaSPlan> planRepo,
            IUnitOfWork unitOfWork)
        {
            _subRepo = subRepo;
            _planRepo = planRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task HandleAsync(StripeAnalytics.Domain.Entities.StripeEvent stripeEvent)
        {
            var evt = EventUtility.ParseEvent(stripeEvent.Payload);

            switch (evt.Type)
            {
                case "checkout.session.completed":
                    await HandleCheckoutCompletedAsync(evt.Data.Object as Session);
                    break;
                case "customer.subscription.created":
                case "customer.subscription.updated":
                    await HandleSubscriptionUpdatedAsync(evt.Data.Object as StripeSubscription);
                    break;
                case "customer.subscription.deleted":
                    await HandleSubscriptionDeletedAsync(evt.Data.Object as StripeSubscription);
                    break;
            }

            await _unitOfWork.CompleteAsync();
        }

        private async Task HandleCheckoutCompletedAsync(Session session)
        {
            if (session?.Metadata == null) return;

            if (session.Metadata.TryGetValue("OrganizationId", out var orgIdStr) &&
                session.Metadata.TryGetValue("PlanId", out var planIdStr))
            {
                var orgId = Guid.Parse(orgIdStr);
                var planId = Guid.Parse(planIdStr);

                var subscription = new OrganizationSubscription
                {
                    OrganizationId = orgId,
                    PlanId = planId,
                    StripeSubscriptionId = session.SubscriptionId,
                    Status = "active",
                    StartDate = DateTime.UtcNow,
                    CreatedAt = DateTime.UtcNow
                };

                await _subRepo.AddAsync(subscription);
            }
        }

        private async Task HandleSubscriptionUpdatedAsync(StripeSubscription stripeSub)
        {
            var subs = await _subRepo.FindAsync(s => s.StripeSubscriptionId == stripeSub.Id);
            var sub = subs.FirstOrDefault();

            if (sub != null)
            {
                sub.Status = stripeSub.Status;
                sub.EndDate = stripeSub.Created.AddMonths(1);
                sub.CancelAtPeriodEnd = stripeSub.CancelAtPeriodEnd;
                _subRepo.Update(sub);
            }
        }

        private async Task HandleSubscriptionDeletedAsync(StripeSubscription stripeSub)
        {
            var subs = await _subRepo.FindAsync(s => s.StripeSubscriptionId == stripeSub.Id);
            var sub = subs.FirstOrDefault();

            if (sub != null)
            {
                sub.Status = "canceled";
                _subRepo.Update(sub);
            }
        }
    }
}
