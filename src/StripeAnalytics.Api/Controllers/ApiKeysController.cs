using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StripeAnalytics.Application.Interfaces;
using StripeAnalytics.Application.Services;
using StripeAnalytics.Domain.Entities;
using StripeAnalytics.Domain.Interfaces;
using System;
using System.Security.Cryptography;
using System.Threading.Tasks;

namespace StripeAnalytics.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ApiKeysController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<ApiKey> _apiKeyRepo;
        private readonly ITenantService _tenantService;
        private readonly AuditLogService _auditLogService;

        public ApiKeysController(IUnitOfWork unitOfWork, IRepository<ApiKey> apiKeyRepo, ITenantService tenantService, AuditLogService auditLogService)
        {
            _unitOfWork = unitOfWork;
            _apiKeyRepo = apiKeyRepo;
            _tenantService = tenantService;
            _auditLogService = auditLogService;
        }

        [HttpGet]
        public async Task<IActionResult> GetKeys()
        {
            var keys = await _apiKeyRepo.FindAsync(k => k.OrganizationId == _tenantService.TenantId);
            return Ok(keys);
        }

        [HttpPost]
        public async Task<IActionResult> CreateKey()
        {
            var key = new ApiKey
            {
                OrganizationId = _tenantService.TenantId,
                KeyValue = GenerateSecureKey(),
                IsActive = true
            };

            await _apiKeyRepo.AddAsync(key);
            await _unitOfWork.CompleteAsync();

            await _auditLogService.LogActionAsync(key.OrganizationId, null, "API Key Creation", "ApiKey", key.ApiKeyId.ToString());

            return Ok(key);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteKey(Guid id)
        {
            var key = await _apiKeyRepo.GetByIdAsync(id);
            if (key != null && key.OrganizationId == _tenantService.TenantId)
            {
                _apiKeyRepo.Remove(key);
                await _unitOfWork.CompleteAsync();
            }
            return Ok();
        }

        private string GenerateSecureKey()
        {
            var bytes = new byte[32];
            using var rng = RandomNumberGenerator.Create();
            rng.GetBytes(bytes);
            return "sk_" + Convert.ToBase64String(bytes).Replace("/", "").Replace("+", "").Substring(0, 32);
        }
    }
}
