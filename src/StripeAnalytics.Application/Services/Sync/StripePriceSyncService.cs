using System;
using System.Threading.Tasks;
using Stripe;
using StripeAnalytics.Domain.Entities;
using StripeAnalytics.Domain.Interfaces;
using StripeAnalytics.Application.Interfaces;

namespace StripeAnalytics.Application.Services.Sync
{
    public class StripePriceSyncService
    {
        private readonly IRepository<StripePrice> _priceRepo;
        private readonly IRepository<Organization> _orgRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEncryptionService _encryptionService;

        public StripePriceSyncService(
            IRepository<StripePrice> priceRepo,
            IRepository<Organization> orgRepo,
            IUnitOfWork unitOfWork,
            IEncryptionService encryptionService)
        {
            _priceRepo = priceRepo;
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
            var service = new PriceService(client);

            var options = new PriceListOptions { Limit = 100, Expand = new System.Collections.Generic.List<string> { "data.product" } };
            var prices = await service.ListAsync(options);

            foreach (var p in prices)
            {
                var existing = await _priceRepo.GetByIdAsync(p.Id);
                if (existing == null)
                {
                    await _priceRepo.AddAsync(new StripePrice
                    {
                        StripePriceId = p.Id,
                        ProductId = p.ProductId,
                        UnitAmount = p.UnitAmount ?? 0,
                        Currency = p.Currency,
                        RecurringInterval = p.Recurring?.Interval,
                        Active = p.Active
                    });
                }
                else
                {
                    existing.UnitAmount = p.UnitAmount ?? 0;
                    existing.Currency = p.Currency;
                    existing.RecurringInterval = p.Recurring?.Interval;
                    existing.Active = p.Active;
                    _priceRepo.Update(existing);
                }
            }

            await _unitOfWork.CompleteAsync();
        }
    }
}
