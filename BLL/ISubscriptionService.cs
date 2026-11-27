using System.Threading;
using System.Threading.Tasks;
using FinanceTracker.Domain.Models.Model;
using Model;

namespace BLL
{
    public interface ISubscriptionService
    {
        Task<SubscriptionPlan> GetPlanAsync(int userId, CancellationToken ct = default);
        Task<bool> IsPremiumAsync(int userId, CancellationToken ct = default);
        Task<DateTime?> GetPremiumUntilAsync(int userId, CancellationToken ct = default);
        Task UpgradeToPremiumAsync(int userId, CancellationToken ct = default);
    }
}
