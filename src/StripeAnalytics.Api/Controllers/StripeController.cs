using Microsoft.AspNetCore.Mvc;
using StripeAnalytics.Application.Interfaces;
using System;
using System.IO;
using System.Threading.Tasks;
using Stripe;

namespace StripeAnalytics.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StripeController : ControllerBase
    {
        private readonly IStripeService _stripeService;
        private readonly IPlanValidationService _planValidationService;
        private readonly string endpointSecret = "whsec_dummy_secret"; // This would come from config in a real app

        public StripeController(IStripeService stripeService, IPlanValidationService planValidationService)
        {
            _stripeService = stripeService;
            _planValidationService = planValidationService;
        }

        [HttpGet("connect/start")]
        public async Task<IActionResult> StartConnect()
        {
            // In a real app, get organizationId from User Claims
            Guid organizationId = Guid.Parse("00000000-0000-0000-0000-000000000001");

            if (!await _planValidationService.CanConnectStripeAccountAsync(organizationId))
            {
                return BadRequest(new { message = "You have reached the limit of Stripe accounts for your plan. Please upgrade." });
            }

            var url = _stripeService.GetConnectUrl(organizationId);
            return Redirect(url);
        }

        [HttpGet("connect/callback")]
        public async Task<IActionResult> ConnectCallback([FromQuery] string code, [FromQuery] string state)
        {
            try
            {
                Guid organizationId = Guid.Parse(state);
                await _stripeService.ProcessConnectCallbackAsync(code, organizationId);
                return Redirect("/settings?stripe=success");
            }
            catch (Exception ex)
            {
                return Redirect($"/settings?stripe=error&message={Uri.EscapeDataString(ex.Message)}");
            }
        }

        [HttpPost("webhook")]
        public async Task<IActionResult> Webhook()
        {
            var json = await new StreamReader(HttpContext.Request.Body).ReadToEndAsync();
            try
            {
                var signature = Request.Headers["Stripe-Signature"].ToString();
                // In production, construction validation should happen in the service or middleware
                await _stripeService.HandleWebhookEventAsync(json, signature);
                return Ok();
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
