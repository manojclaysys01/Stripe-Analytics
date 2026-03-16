using Microsoft.EntityFrameworkCore;
using StripeAnalytics.Application.Interfaces;
using StripeAnalytics.Domain.Entities;
using StripeAnalytics.Domain.Interfaces;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace StripeAnalytics.Application.Services
{
    public class PlanValidationService : IPlanValidationService
    {
        private readonly IRepository<Organization> _orgRepo;
        private readonly IRepository<OrganizationSubscription> _subRepo;
        private readonly IRepository<User> _userRepo;

        public PlanValidationService(
            IRepository<Organization> orgRepo,
            IRepository<OrganizationSubscription> subRepo,
            IRepository<User> userRepo)
        {
            _orgRepo = orgRepo;
            _subRepo = subRepo;
            _userRepo = userRepo;
        }

        private async Task<SaaSPlan?> GetActivePlanAsync(Guid organizationId)
        {
            var subs = await _subRepo.FindAsync(s => s.OrganizationId == organizationId && s.Status == "active");
            var activeSub = subs.OrderByDescending(s => s.CreatedAt).FirstOrDefault();
            
            if (activeSub == null)
            {
                // Logic for default/free plan if no active subscription found
                // For simplicity, let's assume there's always a "Free" plan in the DB
                return null; 
            }

            return activeSub.Plan;
        }

        public async Task<bool> CanConnectStripeAccountAsync(Guid organizationId)
        {
            var org = await _orgRepo.GetByIdAsync(organizationId);
            if (org == null) return false;

            // Simple logic: if they already have one, check plan limit
            if (string.IsNullOrEmpty(org.StripeAccountId)) return true;

            var plan = await GetActivePlanAsync(organizationId);
            if (plan == null) return false; // Or default free limit

            // In our schema, we should probably track multiple accounts if we support them
            // But if we just use StripeAccountId as the primary one, maybe we check count of something else
            // Let's assume for now that if StripeAccountId is set, they've used 1.
            return plan.MaxStripeAccounts > 1; 
        }

        public async Task<bool> CanAddUserAsync(Guid organizationId)
        {
            var users = await _userRepo.FindAsync(u => u.OrganizationId == organizationId);
            int userCount = users.Count();

            var plan = await GetActivePlanAsync(organizationId);
            if (plan == null) return userCount < 1; // Default free limit

            return userCount < plan.MaxUsers;
        }

        public async Task<int> GetAllowedAnalyticsHistoryDaysAsync(Guid organizationId)
        {
            var plan = await GetActivePlanAsync(organizationId);
            if (plan == null) return 30; // Default free limit

            return plan.AnalyticsHistoryDays;
        }
    }
}
