using System;
using System.Threading;
using System.Threading.Tasks;
using BLL.Exceptions;
using DAL;
using FinanceTracker.Domain.Models.Model;
using Model;

namespace BLL
{
    public sealed class SubscriptionService : ISubscriptionService
    {
        private readonly ISubscriptionRepository _repo;
        private readonly IPaymentService _payment;

        public SubscriptionService(ISubscriptionRepository repo, IPaymentService payment)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
            _payment = payment ?? throw new ArgumentNullException(nameof(payment));
        }
        public async Task<bool> IsPremiumAsync(int userId, CancellationToken ct = default)
     => (await GetPlanAsync(userId, ct)) == SubscriptionPlan.Premium;

        public async Task UpgradeToPremiumAsync(int userId, CancellationToken ct = default)
        {
            var (paid, err) = await _payment.ProcessUpgradePaymentAsync(userId, ct);
            if (!paid)
                throw new PaymentFailedException(err ?? "Payment failed.");

            var until = DateTime.UtcNow.AddDays(30);
            await _repo.SetPremiumAsync(userId, until, ct);
        }


        public async Task<SubscriptionPlan> GetPlanAsync(int userId, CancellationToken ct = default)
        {
            var plan = await _repo.GetPlanAsync(userId, ct);

            if (plan == SubscriptionPlan.Premium)
            {
                var until = await _repo.GetPremiumUntilAsync(userId, ct);

                if (until is null || until.Value <= DateTime.UtcNow)
                {
                    await _repo.SetFreeAsync(userId, ct);
                    return SubscriptionPlan.Free;
                }
            }

            return plan;
        }
        public Task<DateTime?> GetPremiumUntilAsync(int userId, CancellationToken ct = default)
    => _repo.GetPremiumUntilAsync(userId, ct);

    }
}
