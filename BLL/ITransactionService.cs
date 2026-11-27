using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Model;
using DAL.Filtering;
using BLL.DTOs;


namespace BLL
{
    public interface ITransactionService
    {
        Task AddAsync(int userId, string name, decimal amount,
                      string category, DateTime date, string type,
                      CancellationToken ct = default);

        Task UpdateAsync(int id, int userId, string name, decimal amount,
                         string category, DateTime date, string type,
                         CancellationToken ct = default);

Task DeleteAsync(int id, int userId, CancellationToken ct = default);
        Task<List<Transaction>> GetForUserAsync(int userId, CancellationToken ct = default);
Task<Transaction?> GetByIdAsync(int id, int userId, CancellationToken ct = default);        Task<FilteredExpensesResult> GetFilteredExpensesAsync(int userId, ExpenseFilter filter, CancellationToken ct = default);

        Task<List<CategoryTotalRow>> GetExpenseTotalsPerCategoryAsync(int userId, CancellationToken ct = default);


    }
}
