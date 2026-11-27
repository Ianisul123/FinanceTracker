using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DAL.Filtering;
using Model;

namespace DAL
{
    public interface IExpenseFilterRepository
    {
        Task<List<Transaction>> GetFilteredAsync(int userId, ExpenseFilter filter, CancellationToken ct = default);
        Task<List<CategoryTotalRow>> GetTotalsPerCategoryAsync(int userId, ExpenseFilter filter, CancellationToken ct = default);
        Task<List<string>> GetDistinctCategoriesAsync(int userId, CancellationToken ct = default);
    }
}
