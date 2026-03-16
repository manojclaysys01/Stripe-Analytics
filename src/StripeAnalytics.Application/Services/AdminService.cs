using StripeAnalytics.Application.Interfaces;
using StripeAnalytics.Domain.Entities;
using StripeAnalytics.Domain.Interfaces;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace StripeAnalytics.Application.Services
{
    public class AdminService : IAdminService
    {
        private readonly IRepository<Organization> _orgRepo;
        private readonly IRepository<OrganizationSubscription> _subRepo;
        private readonly IUnitOfWork _unitOfWork;

        public AdminService(
            IRepository<Organization> orgRepo,
            IRepository<OrganizationSubscription> subRepo,
            IUnitOfWork unitOfWork)
        {
            _orgRepo = orgRepo;
            _subRepo = subRepo;
            _unitOfWork = unitOfWork;
        }

        public async Task<object> GetAllOrganizationsAsync()
        {
            var orgs = await _orgRepo.GetAllAsync();
            return orgs.Select(o => new
            {
                o.OrganizationId,
                o.Name,
                o.Email,
                o.CreatedAt,
                o.IsActive,
                UserCount = o.Users.Count
            });
        }

        public async Task<object> GetAllSubscriptionsAsync()
        {
            var subs = await _subRepo.GetAllAsync();
            return subs.Select(s => new
            {
                s.SubscriptionId,
                OrganizationName = s.Organization.Name,
                PlanName = s.Plan.Name,
                s.Status,
                s.StartDate,
                s.EndDate
            });
        }

        public async Task<object> GetSystemRevenueAsync()
        {
            var subs = await _subRepo.FindAsync(s => s.Status == "active");
            decimal totalMonthlyMRR = subs.Sum(s => s.Plan.PriceMonthly);
            
            return new
            {
                TotalMRR = totalMonthlyMRR,
                ActiveSubscriptions = subs.Count()
            };
        }

        public async Task DisableOrganizationAsync(Guid organizationId)
        {
            var org = await _orgRepo.GetByIdAsync(organizationId);
            if (org != null)
            {
                org.IsActive = false;
                _orgRepo.Update(org);
                await _unitOfWork.CompleteAsync();
            }
        }
    }
}
