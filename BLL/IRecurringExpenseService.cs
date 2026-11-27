using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Model;

namespace BLL
{
    public interface IRecurringExpenseService
    {
        Task<List<RecurringExpense>> GetAllAsync(int userId, CancellationToken ct = default);
        Task CreateAsync(int userId, string name, decimal amount, string frequency, DateTime? nextDueDate, CancellationToken ct = default);
        Task UpdateAsync(int userId, int id, string name, decimal amount, string frequency, DateTime? nextDueDate, CancellationToken ct = default);
        Task DeleteAsync(int userId, int id, CancellationToken ct = default);

        Task<int> GenerateDueTransactionsAsync(int userId, DateTime today, CancellationToken ct = default);
    }
}
