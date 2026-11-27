using System;
using System.Threading;
using System.Threading.Tasks;
using DAL;
using FinanceTracker.Domain.Models.Model;
using Model;

namespace FinanceTracker.Tests.Fakes
{
    public sealed class FakeSubscriptionRepository : ISubscriptionRepository
    {
        public SubscriptionPlan Plan { get; set; } = SubscriptionPlan.Free;
        public DateTime? PremiumUntil { get; set; }

        public int SetFreeCalls { get; private set; }
        public int SetPremiumCalls { get; private set; }

        public Task<SubscriptionPlan> GetPlanAsync(int userId, CancellationToken ct = default)
            => Task.FromResult(Plan);

        public Task UpgradeToPremiumAsync(int userId, CancellationToken ct = default)
        {
            Plan = SubscriptionPlan.Premium;
            return Task.CompletedTask;
        }

        public Task<DateTime?> GetPremiumUntilAsync(int userId, CancellationToken ct = default)
            => Task.FromResult(PremiumUntil);

        public Task SetPremiumAsync(int userId, DateTime premiumUntilUtc, CancellationToken ct = default)
        {
            Plan = SubscriptionPlan.Premium;
            PremiumUntil = premiumUntilUtc;
            SetPremiumCalls++;
            return Task.CompletedTask;
        }

        public Task SetFreeAsync(int userId, CancellationToken ct = default)
        {
            Plan = SubscriptionPlan.Free;
            PremiumUntil = null;
            SetFreeCalls++;
            return Task.CompletedTask;
        }
    }
}
