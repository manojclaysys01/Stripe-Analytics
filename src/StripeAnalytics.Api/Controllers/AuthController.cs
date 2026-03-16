using Microsoft.AspNetCore.Mvc;
using StripeAnalytics.Application.DTOs.Auth;
using StripeAnalytics.Application.Interfaces;
using System.Threading.Tasks;

namespace StripeAnalytics.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IUsageTrackingService _usageTrackingService;

        public AuthController(IAuthService authService, IUsageTrackingService usageTrackingService)
        {
            _authService = authService;
            _usageTrackingService = usageTrackingService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            try
            {
                var response = await _authService.RegisterAsync(request);
                return Ok(response);
            }
            catch (System.Exception ex)
            {
                return BadRequest(new { Message = ex.Message });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                var response = await _authService.LoginAsync(request);
                
                // Track login usage
                // In a real app, retrieve OrganizationId from the response or user object
                var orgId = System.Guid.Empty; // Placeholder
                var ip = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                
                await _usageTrackingService.TrackUsageAsync(orgId, "login_activity", 1);
                
                return Ok(response);
            }
            catch (System.Exception ex)
            {
                return Unauthorized(new { Message = ex.Message });
            }
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> Refresh([FromBody] string token)
        {
            try
            {
                var response = await _authService.RefreshTokenAsync(token);
                return Ok(response);
            }
            catch (System.Exception)
            {
                return Unauthorized();
            }
        }
    }
}
