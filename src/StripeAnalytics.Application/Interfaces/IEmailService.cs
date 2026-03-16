using System.Threading.Tasks;

namespace StripeAnalytics.Application.Interfaces
{
    public interface IEmailService
    {
        Task SendEmailAsync(string to, string subject, string body, bool isHtml = true);
        Task SendWelcomeEmailAsync(string to, string userName);
        Task SendSubscriptionActivatedEmailAsync(string to, string planName);
        Task SendPaymentFailedEmailAsync(string to, string amount, string date);
        Task SendWeeklyReportEmailAsync(string to, string reportHtml);
    }
}
