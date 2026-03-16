using StripeAnalytics.Application.Interfaces;
using StripeAnalytics.Domain.Interfaces;
using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StripeAnalytics.Application.Services
{
    public class ReportGeneratorService
    {
        private readonly IAnalyticsService _analyticsService;

        public ReportGeneratorService(IAnalyticsService analyticsService)
        {
            _analyticsService = analyticsService;
        }

        public async Task<string> GenerateReportHtmlAsync(Guid organizationId, string reportType)
        {
            // Simple HTML generation based on report type
            var sb = new StringBuilder();
            sb.Append("<div style='margin-bottom: 20px;'>");
            sb.Append($"<h3>{reportType}</h3>");

            switch (reportType)
            {
                case "MRR summary":
                    var mrr = await _analyticsService.GetMRRAsync(organizationId);
                    sb.Append($"<p>Current MRR: <strong>${mrr / 100.0:N2}</strong></p>");
                    break;
                case "Revenue summary":
                    var revenue = await _analyticsService.GetRevenueAsync(organizationId);
                    sb.Append($"<p>Total Revenue: <strong>${revenue / 100.0:N2}</strong></p>");
                    break;
                case "Subscription growth":
                    var active = await _analyticsService.GetActiveSubscriptionsAsync(organizationId);
                    sb.Append($"<p>Currently active: {active}</p>");
                    break;
                case "Churn analysis":
                    var churn = await _analyticsService.GetChurnRateAsync(organizationId);
                    sb.Append($"<p>Current Churn Rate: <strong>{churn:P2}</strong></p>");
                    break;
                default:
                    sb.Append("<p>No data available for this report type.</p>");
                    break;
            }

            sb.Append("</div>");
            return sb.ToString();
        }
    }
}
