using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StripeAnalytics.Application.Interfaces;
using System;
using System.Threading.Tasks;

namespace StripeAnalytics.Api.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly IAdminService _adminService;

        public AdminController(IAdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpGet("organizations")]
        public async Task<IActionResult> GetOrganizations()
        {
            var result = await _adminService.GetAllOrganizationsAsync();
            return Ok(result);
        }

        [HttpGet("subscriptions")]
        public async Task<IActionResult> GetSubscriptions()
        {
            var result = await _adminService.GetAllSubscriptionsAsync();
            return Ok(result);
        }

        [HttpGet("revenue")]
        public async Task<IActionResult> GetRevenue()
        {
            var result = await _adminService.GetSystemRevenueAsync();
            return Ok(result);
        }

        [HttpPost("organizations/{id}/disable")]
        public async Task<IActionResult> DisableOrganization(Guid id)
        {
            await _adminService.DisableOrganizationAsync(id);
            return Ok();
        }
    }
}
