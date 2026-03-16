using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StripeAnalytics.Application.Interfaces;
using StripeAnalytics.Application.Services;
using StripeAnalytics.Domain.Entities;
using StripeAnalytics.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace StripeAnalytics.Api.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ExportController : ControllerBase
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IRepository<AnalyticsDaily> _analyticsRepo;
        private readonly IRepository<Subscription> _subscriptionRepo;
        private readonly IRepository<Invoice> _invoiceRepo;
        private readonly ITenantService _tenantService;
        private readonly AuditLogService _auditLogService;

        public ExportController(IUnitOfWork _uow, 
            IRepository<AnalyticsDaily> analyticsRepo,
            IRepository<Subscription> subscriptionRepo,
            IRepository<Invoice> invoiceRepo,
            ITenantService tenantService, 
            AuditLogService auditLogService)
        {
            _unitOfWork = _uow;
            _analyticsRepo = analyticsRepo;
            _subscriptionRepo = subscriptionRepo;
            _invoiceRepo = invoiceRepo;
            _tenantService = tenantService;
            _auditLogService = auditLogService;
        }

        [HttpGet("revenue")]
        public async Task<IActionResult> ExportRevenue(string format = "csv")
        {
            var analytics = await _analyticsRepo.GetAllAsync();
            var data = analytics.Select(a => new { a.Date, a.Revenue, a.MRR });

            await _auditLogService.LogActionAsync(_tenantService.TenantId, null, "Report Export", "Revenue", "N/A", $"Format: {format}");

            return format.ToLower() switch
            {
                "json" => Ok(data),
                "csv" => File(GenerateCsv(data), "text/csv", $"revenue_{DateTime.UtcNow:yyyyMMdd}.csv"),
                _ => BadRequest("Unsupported format")
            };
        }

        [HttpGet("subscriptions")]
        public async Task<IActionResult> ExportSubscriptions(string format = "csv")
        {
            var subscriptions = await _subscriptionRepo.GetAllAsync();
            var data = subscriptions.Select(s => new { s.SubscriptionId, s.Status, s.CurrentPeriodEnd });

            return format.ToLower() switch
            {
                "json" => Ok(data),
                "csv" => File(GenerateCsv(data), "text/csv", $"subscriptions_{DateTime.UtcNow:yyyyMMdd}.csv"),
                _ => BadRequest("Unsupported format")
            };
        }

        [HttpGet("invoices")]
        public async Task<IActionResult> ExportInvoices(string format = "csv")
        {
            var invoices = await _invoiceRepo.GetAllAsync();
            var data = invoices.Select(i => new { i.InvoiceId, Amount = i.AmountPaid, i.Status, i.InvoiceDate });

            return format.ToLower() switch
            {
                "json" => Ok(data),
                "csv" => File(GenerateCsv(data), "text/csv", $"invoices_{DateTime.UtcNow:yyyyMMdd}.csv"),
                _ => BadRequest("Unsupported format")
            };
        }

        private byte[] GenerateCsv<T>(IEnumerable<T> data)
        {
            var sb = new StringBuilder();
            var properties = typeof(T).GetProperties();

            // Header
            sb.AppendLine(string.Join(",", properties.Select(p => p.Name)));

            // Rows
            foreach (var item in data)
            {
                var values = properties.Select(p => p.GetValue(item)?.ToString() ?? "");
                sb.AppendLine(string.Join(",", values.Select(v => $"\"{v.Replace("\"", "\"\"")}\"")));
            }

            return Encoding.UTF8.GetBytes(sb.ToString());
        }
    }
}
