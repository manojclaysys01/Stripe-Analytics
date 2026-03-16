using StripeAnalytics.Domain.Entities;
using StripeAnalytics.Domain.Interfaces;
using System;
using System.Threading.Tasks;

namespace StripeAnalytics.Application.Services
{
    public class AuditLogService
    {
        private readonly IRepository<AuditLog> _auditLogRepo;
        private readonly IUnitOfWork _unitOfWork;

        public AuditLogService(IRepository<AuditLog> auditLogRepo, IUnitOfWork unitOfWork)
        {
            _auditLogRepo = auditLogRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task LogActionAsync(Guid organizationId, Guid? userId, string action, string entityName, string entityId, string? metadata = null)
        {
            var auditLog = new AuditLog
            {
                OrganizationId = organizationId,
                UserId = userId,
                Action = action,
                EntityName = entityName,
                EntityId = entityId,
                Metadata = metadata
            };

            await _auditLogRepo.AddAsync(auditLog);
            await _unitOfWork.CompleteAsync();
        }
    }
}
