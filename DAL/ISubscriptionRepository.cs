using System.Threading;
using System.Threading.Tasks;
using FinanceTracker.Domain.Models.Model;
using Model;

namespace DAL
{
    public interface ISubscriptionRepository
    {
        Task<SubscriptionPlan> GetPlanAsync(int userId, CancellationToken ct = default);
        Task<DateTime?> GetPremiumUntilAsync(int userId, CancellationToken ct = default);
        Task SetPremiumAsync(int userId, DateTime premiumUntilUtc, CancellationToken ct = default);
        Task SetFreeAsync(int userId, CancellationToken ct = default);
    }
}
