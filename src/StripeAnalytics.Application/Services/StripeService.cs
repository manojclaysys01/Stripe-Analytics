using Stripe;
using StripeAnalytics.Application.Interfaces;
using StripeAnalytics.Domain.Entities;
using StripeAnalytics.Domain.Interfaces;
using System;
using System.Threading.Tasks;

namespace StripeAnalytics.Application.Services
{
    public class StripeService : IStripeService
    {
        private readonly IRepository<StripeAnalytics.Domain.Entities.StripeEvent> _eventRepo;
        private readonly IRepository<Organization> _orgRepo;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IEncryptionService _encryptionService;
        private readonly IStripeSyncService _syncService;

        public StripeService(
            IRepository<StripeAnalytics.Domain.Entities.StripeEvent> eventRepo,
            IRepository<Organization> orgRepo,
            IUnitOfWork unitOfWork,
            IEncryptionService encryptionService,
            IStripeSyncService syncService)
        {
            _eventRepo = eventRepo;
            _orgRepo = orgRepo;
            _unitOfWork = unitOfWork;
            _encryptionService = encryptionService;
            _syncService = syncService;
        }

        public string GetConnectUrl(Guid organizationId)
        {
            var options = new OAuthTokenCreateOptions
            {
                // In a real app, these would come from config
            };
            // Stripe OAuth URL construction (simplified)
            string clientId = "ca_dummy_client_id";
            string redirectUri = "https://localhost:5001/api/stripe/connect/callback";
            return $"https://connect.stripe.com/oauth/authorize?response_type=code&client_id={clientId}&scope=read_write&state={organizationId}&redirect_uri={redirectUri}";
        }

        public async Task ProcessConnectCallbackAsync(string code, Guid organizationId)
        {
            var options = new OAuthTokenCreateOptions
            {
                GrantType = "authorization_code",
                Code = code,
            };

            var service = new OAuthTokenService();
            var response = await service.CreateAsync(options);

            var org = await _orgRepo.GetByIdAsync(organizationId);
            if (org != null)
            {
                org.StripeAccountId = response.StripeUserId;
                org.StripeAccessToken = _encryptionService.Encrypt(response.AccessToken);
                org.StripeRefreshToken = _encryptionService.Encrypt(response.RefreshToken);
                org.StripePublishableKey = response.StripePublishableKey;
                org.StripeScope = response.Scope;

                _orgRepo.Update(org);
                await _unitOfWork.CompleteAsync();

                // Start initial sync
                await _syncService.SyncAllAsync(organizationId);
            }
        }

        public async Task HandleWebhookEventAsync(string eventPayload, string signature)
        {
            // In a real app, validate signature here or in controller
            var evt = EventUtility.ParseEvent(eventPayload);
            
            // Check for duplicate event
            var existing = await _eventRepo.GetByIdAsync(evt.Id);
            if (existing != null) return;

            var stripeEvent = new StripeAnalytics.Domain.Entities.StripeEvent
            {
                EventId = evt.Id,
                Type = evt.Type,
                Payload = eventPayload,
                ReceivedAt = DateTime.UtcNow,
                Processed = false
            };

            await _eventRepo.AddAsync(stripeEvent);
            await _unitOfWork.CompleteAsync();
        }

        public async Task SyncAccountDataAsync(Guid organizationId)
        {
            await _syncService.SyncAllAsync(organizationId);
        }
    }
}
