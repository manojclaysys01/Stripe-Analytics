using System;
using System.Threading.Tasks;
using Stripe;
using DomainEntities = StripeAnalytics.Domain.Entities;
using StripeAnalytics.Domain.Interfaces;
using StripeAnalytics.Application.Interfaces;
using StripeInvoice = Stripe.Invoice;

namespace StripeAnalytics.Application.Services.Sync
{
    public class StripeInvoiceSyncService
    {
        private readonly IRepository<DomainEntities.Invoice> _invoiceRepo;
        private readonly IRepository<DomainEntities.Organization> _orgRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEncryptionService _encryptionService;

        public StripeInvoiceSyncService(
            IRepository<DomainEntities.Invoice> invoiceRepo,
            IRepository<DomainEntities.Organization> orgRepo,
            IUnitOfWork unitOfWork,
            IEncryptionService encryptionService)
        {
            _invoiceRepo = invoiceRepo;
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
            var service = new InvoiceService(client);

            var options = new InvoiceListOptions { Limit = 100 };
            var invoices = await service.ListAsync(options);

            foreach (Stripe.Invoice i in invoices)
            {
                var existing = await _invoiceRepo.GetByIdAsync(i.Id);
                if (existing == null)
                {
                    await _invoiceRepo.AddAsync(new DomainEntities.Invoice
                    {
                        InvoiceId = i.Id,
                        SubscriptionId = i.Id,
                        AmountDue = i.AmountDue,
                        AmountPaid = i.AmountPaid,
                        Currency = i.Currency,
                        Status = i.Status,
                        InvoiceDate = i.Created
                    });
                }
                else
                {
                    existing.AmountPaid = i.AmountPaid;
                    existing.Status = i.Status;
                    _invoiceRepo.Update(existing);
                }
            }

            await _unitOfWork.CompleteAsync();
        }
    }
}
