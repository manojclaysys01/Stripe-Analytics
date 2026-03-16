using Microsoft.Extensions.Configuration;
using Stripe;
using Stripe.Checkout;
using StripeAnalytics.Application.Interfaces;
using StripeAnalytics.Domain.Entities;
using StripeAnalytics.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace StripeAnalytics.Application.Services
{
    public class BillingService : IBillingService
    {
        private readonly IRepository<SaaSPlan> _planRepo;
        private readonly IRepository<Organization> _orgRepo;
        private readonly IRepository<OrganizationSubscription> _subRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IConfiguration _configuration;

        public BillingService(
            IRepository<SaaSPlan> planRepo,
            IRepository<Organization> orgRepo,
            IRepository<OrganizationSubscription> subRepo,
            IUnitOfWork unitOfWork,
            IConfiguration configuration)
        {
            _planRepo = planRepo;
            _orgRepo = orgRepo;
            _subRepo = subRepo;
            _unitOfWork = unitOfWork;
            _configuration = configuration;
            
            StripeConfiguration.ApiKey = _configuration["Stripe:SecretKey"] ?? "sk_test_dummy";
        }

        public async Task<string> CreateCheckoutSessionAsync(Guid organizationId, Guid planId, string successUrl, string cancelUrl)
        {
            var org = await _orgRepo.GetByIdAsync(organizationId);
            var plan = await _planRepo.GetByIdAsync(planId);

            if (org == null || plan == null)
            {
                throw new Exception("Organization or Plan not found");
            }

            if (string.IsNullOrEmpty(plan.StripePriceId))
            {
                throw new Exception("Plan is not configured with a Stripe Price ID");
            }

            var options = new SessionCreateOptions
            {
                PaymentMethodTypes = new List<string> { "card" },
                LineItems = new List<SessionLineItemOptions>
                {
                    new SessionLineItemOptions
                    {
                        Price = plan.StripePriceId,
                        Quantity = 1,
                    },
                },
                Mode = "subscription",
                SuccessUrl = successUrl,
                CancelUrl = cancelUrl,
                ClientReferenceId = organizationId.ToString(),
                Metadata = new Dictionary<string, string>
                {
                    { "OrganizationId", organizationId.ToString() },
                    { "PlanId", planId.ToString() }
                }
            };

            var service = new SessionService();
            Session session = await service.CreateAsync(options);

            return session.Url;
        }
    }
}
