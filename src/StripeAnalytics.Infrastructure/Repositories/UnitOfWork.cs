using StripeAnalytics.Domain.Interfaces;
using StripeAnalytics.Infrastructure.Data;
using System.Threading;
using System.Threading.Tasks;

namespace StripeAnalytics.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly StripeAnalyticsDbContext _context;

        public UnitOfWork(StripeAnalyticsDbContext context)
        {
            _context = context;
        }

        public async Task<int> CompleteAsync(CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
