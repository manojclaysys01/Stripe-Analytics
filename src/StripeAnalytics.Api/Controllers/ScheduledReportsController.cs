using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StripeAnalytics.Application.Interfaces;
using StripeAnalytics.Domain.Entities;
using StripeAnalytics.Domain.Interfaces;
using System;
using System.Threading.Tasks;

namespace StripeAnalytics.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ScheduledReportsController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<ScheduledReport> _reportRepo;
        private readonly ITenantService _tenantService;

        public ScheduledReportsController(IUnitOfWork unitOfWork, IRepository<ScheduledReport> reportRepo, ITenantService tenantService)
        {
            _unitOfWork = unitOfWork;
            _reportRepo = reportRepo;
            _tenantService = tenantService;
        }

        [HttpGet]
        public async Task<IActionResult> GetReports()
        {
            var reports = await _reportRepo.FindAsync(r => r.OrganizationId == _tenantService.TenantId);
            return Ok(reports);
        }

        [HttpPost]
        public async Task<IActionResult> CreateReport([FromBody] ScheduledReport report)
        {
            report.OrganizationId = _tenantService.TenantId;
            report.CreatedAt = DateTime.UtcNow;
            
            await _reportRepo.AddAsync(report);
            await _unitOfWork.CompleteAsync();

            return Ok(report);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteReport(Guid id)
        {
            var report = await _reportRepo.GetByIdAsync(id);
            if (report != null && report.OrganizationId == _tenantService.TenantId)
            {
                _reportRepo.Remove(report);
                await _unitOfWork.CompleteAsync();
            }
            return Ok();
        }
    }
}
