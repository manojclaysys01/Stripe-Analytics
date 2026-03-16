using System;
using System.Threading.Tasks;
using Stripe;
using StripeAnalytics.Domain.Entities;
using StripeAnalytics.Domain.Interfaces;
using StripeAnalytics.Application.Interfaces;

namespace StripeAnalytics.Application.Services.Sync
{
    public class StripeProductSyncService
    {
        private readonly IRepository<StripeProduct> _productRepo;
        private readonly IRepository<Organization> _orgRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEncryptionService _encryptionService;

        public StripeProductSyncService(
            IRepository<StripeProduct> productRepo,
            IRepository<Organization> orgRepo,
            IUnitOfWork unitOfWork,
            IEncryptionService encryptionService)
        {
            _productRepo = productRepo;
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
            var service = new ProductService(client);

            var options = new ProductListOptions { Limit = 100 };
            var products = await service.ListAsync(options);

            foreach (var p in products)
            {
                var existing = await _productRepo.GetByIdAsync(p.Id);
                if (existing == null)
                {
                    await _productRepo.AddAsync(new StripeProduct
                    {
                        StripeProductId = p.Id,
                        OrganizationId = organizationId,
                        Name = p.Name,
                        Description = p.Description,
                        Active = p.Active
                    });
                }
                else
                {
                    existing.Name = p.Name;
                    existing.Description = p.Description;
                    existing.Active = p.Active;
                    _productRepo.Update(existing);
                }
            }

            await _unitOfWork.CompleteAsync();
        }
    }
}
