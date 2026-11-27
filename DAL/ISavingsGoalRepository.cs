using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FinanceTracker.Domain.Models;
using Model;

namespace DAL
{
    public interface ISavingsGoalRepository
    {
        Task<int> CreateAsync(SavingsGoal goal, CancellationToken ct = default);
        Task<List<SavingsGoal>> GetByUserAsync(int userId, CancellationToken ct = default);
        Task<SavingsGoal?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<bool> AddFundsAsync(int goalId, int userId, decimal amount, CancellationToken ct = default);
    }
}
