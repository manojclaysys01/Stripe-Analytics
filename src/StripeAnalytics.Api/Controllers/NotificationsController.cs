using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StripeAnalytics.Application.Interfaces;
using StripeAnalytics.Application.Services;
using System;
using System.Threading.Tasks;

namespace StripeAnalytics.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationsController : ControllerBase
    {
        private readonly NotificationService _notificationService;
        private readonly ITenantService _tenantService;

        public NotificationsController(NotificationService notificationService, ITenantService tenantService)
        {
            _notificationService = notificationService;
            _tenantService = tenantService;
        }

        [HttpGet]
        public async Task<IActionResult> GetNotifications()
        {
            var notifications = await _notificationService.GetNotificationsAsync(_tenantService.TenantId);
            return Ok(notifications);
        }

        [HttpPost("{id}/mark-read")]
        public async Task<IActionResult> MarkRead(Guid id)
        {
            await _notificationService.MarkAsReadAsync(id);
            return Ok();
        }
    }
}
