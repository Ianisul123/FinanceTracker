using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using BLL.Exceptions;
using DAL;
using FinanceTracker.Domain.Models;
using Model;

namespace BLL
{
    public sealed class SavingsGoalService : ISavingsGoalService
    {
        private readonly ISavingsGoalRepository _repo;
        private readonly ISubscriptionService _subscription;

        public SavingsGoalService(ISavingsGoalRepository repo, ISubscriptionService subscription)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
            _subscription = subscription ?? throw new ArgumentNullException(nameof(subscription));
        }

        public async Task<List<SavingsGoal>> GetGoalsAsync(int userId, CancellationToken ct = default)
        {
            await EnsurePremiumAsync(userId, ct);
            return await _repo.GetByUserAsync(userId, ct);
        }

        public async Task CreateGoalAsync(int userId, string name, decimal targetAmount, DateTime deadline, CancellationToken ct = default)
        {
            await EnsurePremiumAsync(userId, ct);

            if (string.IsNullOrWhiteSpace(name) || name.Trim().Length is < 1 or > 100)
                throw new ArgumentException("Goal name must be between 1 and 100 characters.");

            if (targetAmount <= 0)
                throw new ArgumentException("Target amount must be positive.");

            if (deadline.Date < DateTime.Today)
                throw new ArgumentException("Deadline cannot be in the past.");

            var goal = new SavingsGoal(userId, targetAmount, deadline.Date, name.Trim());

            var id = await _repo.CreateAsync(goal, ct);
            if (id <= 0)
                throw new InvalidOperationException("System failed to save goal.");
        }

        public async Task AddFundsAsync(int userId, int goalId, decimal amount, CancellationToken ct = default)
        {
            await EnsurePremiumAsync(userId, ct);

            if (amount <= 0)
                throw new ArgumentException("Amount must be positive.");

            var goal = await _repo.GetByIdAsync(goalId, ct);
            if (goal is null || goal.UserID != userId)
                throw new InvalidOperationException("Savings goal not found.");

            if (goal.IsCompleted || goal.CurrentAmount >= goal.TargetAmount)
                throw new InvalidOperationException("This goal is already completed.");

            var ok = await _repo.AddFundsAsync(goalId, userId, amount, ct);
            if (!ok)
                throw new InvalidOperationException("This goal is already completed.");
        }


        private async Task EnsurePremiumAsync(int userId, CancellationToken ct)
        {
            if (!await _subscription.IsPremiumAsync(userId, ct))
                throw new PremiumRequiredException("Premium subscription required for Savings Goals.");
        }
    }
}
