using StripeAnalytics.Application.Interfaces;
using StripeAnalytics.Domain.Entities;
using StripeAnalytics.Domain.Interfaces;
using System;
using System.Threading.Tasks;

namespace StripeAnalytics.Application.Services
{
    public class UsageTrackingService : IUsageTrackingService
    {
        private readonly IRepository<UsageMetric> _usageRepo;
        private readonly IUnitOfWork _unitOfWork;

        public UsageTrackingService(IRepository<UsageMetric> usageRepo, IUnitOfWork unitOfWork)
        {
            _usageRepo = usageRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task TrackUsageAsync(Guid organizationId, string metricType, int value = 1)
        {
            var metric = new UsageMetric
            {
                OrganizationId = organizationId,
                MetricType = metricType,
                MetricValue = value,
                RecordedAt = DateTime.UtcNow
            };

            await _usageRepo.AddAsync(metric);
            await _unitOfWork.CompleteAsync();
        }
    }
}
