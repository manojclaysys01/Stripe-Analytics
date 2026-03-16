using System;
using System.Threading.Tasks;
using Stripe;
using DomainEntities = StripeAnalytics.Domain.Entities;
using StripeAnalytics.Domain.Interfaces;
using StripeAnalytics.Application.Interfaces;
using StripeSubscription = Stripe.Subscription;

namespace StripeAnalytics.Application.Services.Sync
{
    public class StripeSubscriptionSyncService
    {
        private readonly IRepository<DomainEntities.Subscription> _subscriptionRepo;
        private readonly IRepository<DomainEntities.Organization> _orgRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEncryptionService _encryptionService;

        public StripeSubscriptionSyncService(
            IRepository<DomainEntities.Subscription> subscriptionRepo,
            IRepository<DomainEntities.Organization> orgRepo,
            IUnitOfWork unitOfWork,
            IEncryptionService encryptionService)
        {
            _subscriptionRepo = subscriptionRepo;
            _orgRepo = orgRepo;
            _unitOfWork = unitOfWork;
            _encryptionService = encryptionService;
        }

        public async Task SyncAsync(Guid organizationId)
        {
            var org = await _orgRepo.GetByIdAsync(organizationId);
            if (org == null || string.IsNullOrEmpty(org.StripeAccessToken)) return;

            string decryptedToken = _encryptionService.Decrypt(org.StripeAccessToken);
            var client = new StripeClient(decryptedToken);
            var service = new SubscriptionService(client);

            var options = new SubscriptionListOptions { Limit = 100, Status = "all" };
            var subscriptions = await service.ListAsync(options);

            foreach (Stripe.Subscription s in subscriptions)
            {
                var existing = await _subscriptionRepo.GetByIdAsync(s.Id);
                if (existing == null)
                {
                    await _subscriptionRepo.AddAsync(new DomainEntities.Subscription
                    {
                        SubscriptionId = s.Id,
                        CustomerId = s.CustomerId,
                        PriceId = s.Items.Data[0].Price.Id,
                        Status = s.Status,
                        CurrentPeriodStart = s.Created,
                        CurrentPeriodEnd = s.Created.AddMonths(1),
                        CancelAtPeriodEnd = s.CancelAtPeriodEnd,
                        CreatedAt = s.Created
                    });
                }
                else
                {
                    existing.Status = s.Status;
                    existing.CurrentPeriodStart = s.Created;
                    existing.CurrentPeriodEnd = s.Created.AddMonths(1);
                    existing.CancelAtPeriodEnd = s.CancelAtPeriodEnd;
                    _subscriptionRepo.Update(existing);
                }
            }

            await _unitOfWork.CompleteAsync();
        }
    }
}
