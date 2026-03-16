using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Stripe;
using StripeAnalytics.Application.Interfaces;
using StripeAnalytics.Domain.Entities;
using StripeAnalytics.Domain.Interfaces;

namespace StripeAnalytics.Application.Services.Sync
{
    public class StripeCustomerSyncService
    {
        private readonly IRepository<StripeCustomer> _customerRepo;
        private readonly IRepository<Organization> _orgRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEncryptionService _encryptionService;

        public StripeCustomerSyncService(
            IRepository<StripeCustomer> customerRepo,
            IRepository<Organization> orgRepo,
            IUnitOfWork unitOfWork,
            IEncryptionService encryptionService)
        {
            _customerRepo = customerRepo;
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
            var service = new CustomerService(client);

            var options = new CustomerListOptions
            {
                Limit = 100,
            };

            var stripeCustomers = await service.ListAsync(options);

            foreach (var sc in stripeCustomers)
            {
                var existing = await _customerRepo.GetByIdAsync(sc.Id);
                if (existing == null)
                {
                    await _customerRepo.AddAsync(new StripeCustomer
                    {
                        StripeCustomerId = sc.Id,
                        OrganizationId = organizationId,
                        Email = sc.Email,
                        Name = sc.Name,
                        Currency = sc.Currency,
                        Created = sc.Created
                    });
                }
                else
                {
                    existing.Email = sc.Email;
                    existing.Name = sc.Name;
                    existing.Currency = sc.Currency;
                    _customerRepo.Update(existing);
                }
            }

            await _unitOfWork.CompleteAsync();
        }
    }
}
