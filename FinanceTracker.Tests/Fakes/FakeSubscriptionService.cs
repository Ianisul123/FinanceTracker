using System;
using System.Threading;
using System.Threading.Tasks;
using BLL;
using FinanceTracker.Domain.Models.Model;

namespace FinanceTracker.Tests.Fakes
{
    public sealed class FakeSubscriptionService : ISubscriptionService
    {
        public bool IsPremium { get; set; } = true;

        public Task<SubscriptionPlan> GetPlanAsync(int userId, CancellationToken ct = default)
            => Task.FromResult(IsPremium ? SubscriptionPlan.Premium : SubscriptionPlan.Free);

        public Task<bool> IsPremiumAsync(int userId, CancellationToken ct = default)
            => Task.FromResult(IsPremium);

        public Task<DateTime?> GetPremiumUntilAsync(int userId, CancellationToken ct = default)
            => Task.FromResult(IsPremium ? DateTime.UtcNow.AddDays(30) : (DateTime?)null);

        public Task UpgradeToPremiumAsync(int userId, CancellationToken ct = default)
            => Task.CompletedTask;
    }
}
