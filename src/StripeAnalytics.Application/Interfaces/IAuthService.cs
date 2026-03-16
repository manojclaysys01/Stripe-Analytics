using System.Threading.Tasks;
using StripeAnalytics.Application.DTOs.Auth;

namespace StripeAnalytics.Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthResponse> RegisterAsync(RegisterRequest request);
        Task<AuthResponse> LoginAsync(LoginRequest request);
        Task<AuthResponse> RefreshTokenAsync(string token);
    }
}
