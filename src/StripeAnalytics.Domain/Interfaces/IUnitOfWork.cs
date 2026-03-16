using System;
using System.Threading;
using System.Threading.Tasks;

namespace StripeAnalytics.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        Task<int> CompleteAsync(CancellationToken cancellationToken = default);
    }
}
