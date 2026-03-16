using StripeAnalytics.Application.Interfaces;
using StripeAnalytics.Domain.Entities;
using StripeAnalytics.Domain.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace StripeAnalytics.Application.Services
{
    public class NotificationService
    {
        private readonly IRepository<Notification> _notificationRepo;
        private readonly IUnitOfWork _unitOfWork;

        public NotificationService(IRepository<Notification> notificationRepo, IUnitOfWork unitOfWork)
        {
            _notificationRepo = notificationRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task CreateNotificationAsync(Guid organizationId, string title, string message)
        {
            var notification = new Notification
            {
                OrganizationId = organizationId,
                Title = title,
                Message = message
            };

            await _notificationRepo.AddAsync(notification);
            await _unitOfWork.CompleteAsync();
        }

        public async Task<IEnumerable<Notification>> GetNotificationsAsync(Guid organizationId)
        {
            return await _notificationRepo.FindAsync(n => n.OrganizationId == organizationId);
        }

        public async Task MarkAsReadAsync(Guid notificationId)
        {
            var notification = await _notificationRepo.GetByIdAsync(notificationId);
            if (notification != null)
            {
                notification.IsRead = true;
                _notificationRepo.Update(notification);
                await _unitOfWork.CompleteAsync();
            }
        }
    }
}
