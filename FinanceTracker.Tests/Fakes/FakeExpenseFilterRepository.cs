using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DAL;
using DAL.Filtering;
using Model;

namespace FinanceTracker.Tests.Fakes
{
    public sealed class FakeExpenseFilterRepository : IExpenseFilterRepository
    {
        public List<Transaction> FilteredToReturn { get; set; } = new();
        public List<CategoryTotalRow> TotalsToReturn { get; set; } = new();
        public List<string> CategoriesToReturn { get; set; } = new();

        public int FilterCalls { get; private set; }
        public int TotalsCalls { get; private set; }
        public int CategoriesCalls { get; private set; }

        public int? LastUserId { get; private set; }
        public ExpenseFilter? LastFilter { get; private set; }

        public Task<List<Transaction>> GetFilteredAsync(int userId, ExpenseFilter filter, CancellationToken ct = default)
        {
            FilterCalls++;
            LastUserId = userId;
            LastFilter = Clone(filter);
            return Task.FromResult(FilteredToReturn.ToList());
        }

        public Task<List<CategoryTotalRow>> GetTotalsPerCategoryAsync(int userId, ExpenseFilter filter, CancellationToken ct = default)
        {
            TotalsCalls++;
            LastUserId = userId;
            LastFilter = Clone(filter);
            return Task.FromResult(TotalsToReturn.ToList());
        }

        public Task<List<string>> GetDistinctCategoriesAsync(int userId, CancellationToken ct = default)
        {
            CategoriesCalls++;
            LastUserId = userId;
            return Task.FromResult(CategoriesToReturn.ToList());
        }

        private static ExpenseFilter Clone(ExpenseFilter f) =>
            new ExpenseFilter
            {
                Category = f.Category,
                Type = f.Type,
                From = f.From,
                To = f.To
            };
    }
}
