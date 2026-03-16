using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StripeAnalytics.Application.Interfaces;
using System;
using System.Threading.Tasks;

namespace StripeAnalytics.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class BillingController : ControllerBase
    {
        private readonly IBillingService _billingService;

        public BillingController(IBillingService billingService)
        {
            _billingService = billingService;
        }

        [HttpPost("create-checkout-session")]
        public async Task<IActionResult> CreateCheckoutSession([FromBody] CreateCheckoutRequest request)
        {
            try
            {
                // In a real app, validate that the user belongs to the organization
                string successUrl = "https://localhost:4200/billing/success?session_id={CHECKOUT_SESSION_ID}";
                string cancelUrl = "https://localhost:4200/billing/cancel";

                var url = await _billingService.CreateCheckoutSessionAsync(request.OrganizationId, request.PlanId, successUrl, cancelUrl);
                return Ok(new { url });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }

    public class CreateCheckoutRequest
    {
        public Guid OrganizationId { get; set; }
        public Guid PlanId { get; set; }
    }
}
