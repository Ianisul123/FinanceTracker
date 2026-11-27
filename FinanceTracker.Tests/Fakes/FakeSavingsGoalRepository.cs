using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DAL;
using FinanceTracker.Domain.Models;
using Model; // SavingsGoal (la tine e în Model)

namespace FinanceTracker.Tests.Fakes
{
    public sealed class FakeSavingsGoalRepository : ISavingsGoalRepository
    {
        public List<SavingsGoal> Goals { get; } = new();
        private int _nextId = 1;

        public bool ForceCreateFail { get; set; } = false;

        public int CreateCalls { get; private set; }
        public int AddFundsCalls { get; private set; }
        public int GetByUserCalls { get; private set; }
        public int GetByIdCalls { get; private set; }

        public Task<int> CreateAsync(SavingsGoal goal, CancellationToken ct = default)
        {
            CreateCalls++;

            if (ForceCreateFail) return Task.FromResult(0);

            goal.ID = _nextId++;
            Goals.Add(goal);

            return Task.FromResult(goal.ID);
        }

        public Task<List<SavingsGoal>> GetByUserAsync(int userId, CancellationToken ct = default)
        {
            GetByUserCalls++;

            var list = Goals.Where(g => g.UserID == userId)
                            .OrderBy(g => g.IsCompleted)
                            .ThenBy(g => g.Deadline)
                            .ToList();

            return Task.FromResult(list);
        }

        public Task<SavingsGoal?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            GetByIdCalls++;
            return Task.FromResult(Goals.FirstOrDefault(g => g.ID == id));
        }

        public Task<bool> AddFundsAsync(int goalId, int userId, decimal amount, CancellationToken ct = default)
        {
            AddFundsCalls++;

            var g = Goals.FirstOrDefault(x => x.ID == goalId && x.UserID == userId);
            if (g is null) return Task.FromResult(false);

            if (g.IsCompleted) return Task.FromResult(false);

            var newAmount = g.CurrentAmount + amount;

            if (newAmount >= g.TargetAmount)
            {
                g.LoadFromDb(
                    currentAmount: g.TargetAmount,
                    isCompleted: true,
                    completedAt: g.CompletedAt ?? DateTime.UtcNow
                );
            }
            else
            {
                g.LoadFromDb(
                    currentAmount: newAmount,
                    isCompleted: false,
                    completedAt: g.CompletedAt
                );
            }

            return Task.FromResult(true);
        }
    }
}
