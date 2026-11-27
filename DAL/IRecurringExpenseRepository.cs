using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Model;

namespace DAL
{
    public interface IRecurringExpenseRepository
    {
        Task<int> CreateAsync(RecurringExpense r, CancellationToken ct = default);
        Task<bool> UpdateAsync(RecurringExpense r, CancellationToken ct = default);
        Task<bool> DeleteAsync(int id, int userId, CancellationToken ct = default);

        Task<RecurringExpense?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<List<RecurringExpense>> GetByUserAsync(int userId, CancellationToken ct = default);

        Task<List<RecurringExpense>> GetDueAsync(int userId, DateTime today, CancellationToken ct = default);
        Task<bool> UpdateNextDueDateAsync(int id, int userId, DateTime nextDueDate, CancellationToken ct = default);
    }
}
