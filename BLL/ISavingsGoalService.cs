using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FinanceTracker.Domain.Models;
using Model;

namespace BLL
{
    public interface ISavingsGoalService
    {
        Task<List<SavingsGoal>> GetGoalsAsync(int userId, CancellationToken ct = default);
        Task CreateGoalAsync(int userId, string name, decimal targetAmount, DateTime deadline, CancellationToken ct = default);
        Task AddFundsAsync(int userId, int goalId, decimal amount, CancellationToken ct = default);
    }
}
