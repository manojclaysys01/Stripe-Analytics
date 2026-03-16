using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using StripeAnalytics.Application.Interfaces;
using System;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace StripeAnalytics.Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<EmailService> _logger;

        public EmailService(IConfiguration configuration, ILogger<EmailService> logger)
        {
            _configuration = configuration;
            _logger = logger;
        }

        public async Task SendEmailAsync(string to, string subject, string body, bool isHtml = true)
        {
            try
            {
                var smtpHost = _configuration["EmailSettings:SmtpHost"];
                var smtpPort = int.Parse(_configuration["EmailSettings:SmtpPort"] ?? "587");
                var smtpUser = _configuration["EmailSettings:SmtpUser"];
                var smtpPass = _configuration["EmailSettings:SmtpPass"];
                var fromEmail = _configuration["EmailSettings:FromEmail"] ?? "noreply@stripeanalytics.com";

                using var client = new SmtpClient(smtpHost, smtpPort)
                {
                    Credentials = new NetworkCredential(smtpUser, smtpPass),
                    EnableSsl = true
                };

                var mailMessage = new MailMessage
                {
                    From = new MailAddress(fromEmail),
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = isHtml
                };
                mailMessage.To.Add(to);

                await client.SendMailAsync(mailMessage);
                _logger.LogInformation("Email sent to {To} with subject {Subject}", to, subject);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending email to {To}", to);
            }
        }

        public async Task SendWelcomeEmailAsync(string to, string userName)
        {
            var subject = "Welcome to Stripe Analytics!";
            var body = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: auto; padding: 20px; border: 1px solid #eee;'>
                    <h2 style='color: #6772e5;'>Welcome, {userName}!</h2>
                    <p>We're excited to have you on board. Stripe Analytics helps you track your MRR, churn, and growth with ease.</p>
                    <p>Connect your Stripe account to get started.</p>
                    <a href='https://dashboard.stripeanalytics.com' style='display: inline-block; padding: 10px 20px; background-color: #6772e5; color: white; text-decoration: none; border-radius: 5px;'>Go to Dashboard</a>
                    <p>Cheers,<br/>The Stripe Analytics Team</p>
                </div>";
            await SendEmailAsync(to, subject, body);
        }

        public async Task SendSubscriptionActivatedEmailAsync(string to, string planName)
        {
            var subject = "Subscription Activated";
            var body = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: auto; padding: 20px; border: 1px solid #eee;'>
                    <h2 style='color: #24b47e;'>Success!</h2>
                    <p>Your subscription to the <strong>{planName}</strong> plan has been activated.</p>
                    <p>You now have access to advanced analytics features.</p>
                    <p>Cheers,<br/>The Stripe Analytics Team</p>
                </div>";
            await SendEmailAsync(to, subject, body);
        }

        public async Task SendPaymentFailedEmailAsync(string to, string amount, string date)
        {
            var subject = "Payment Failed";
            var body = $@"
                <div style='font-family: Arial, sans-serif; max-width: 600px; margin: auto; padding: 20px; border: 1px solid #eee;'>
                    <h2 style='color: #e25959;'>Payment Issue</h2>
                    <p>We were unable to process your payment of <strong>{amount}</strong> on {date}.</p>
                    <p>Please update your payment method in the settings to avoid service interruption.</p>
                    <a href='https://dashboard.stripeanalytics.com/settings/billing' style='display: inline-block; padding: 10px 20px; background-color: #e25959; color: white; text-decoration: none; border-radius: 5px;'>Update Billing</a>
                    <p>Cheers,<br/>The Stripe Analytics Team</p>
                </div>";
            await SendEmailAsync(to, subject, body);
        }

        public async Task SendWeeklyReportEmailAsync(string to, string reportHtml)
        {
            var subject = "Your Weekly Analytics Report";
            var body = $@"
                <div style='font-family: Arial, sans-serif; max-width: 800px; margin: auto; padding: 20px; border: 1px solid #eee;'>
                    <h2 style='color: #6772e5;'>Weekly Performance Summary</h2>
                    {reportHtml}
                    <hr/>
                    <p>View the full dashboard for more details.</p>
                    <a href='https://dashboard.stripeanalytics.com' style='display: inline-block; padding: 10px 20px; background-color: #6772e5; color: white; text-decoration: none; border-radius: 5px;'>Dashboard</a>
                </div>";
            await SendEmailAsync(to, subject, body);
        }
    }
}
