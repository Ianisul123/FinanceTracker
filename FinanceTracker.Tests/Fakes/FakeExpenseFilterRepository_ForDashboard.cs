using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DAL;
using DAL.Filtering;
using Model;

namespace FinanceTracker.Tests.Fakes
{
    public sealed class FakeExpenseFilterRepository_ForDashboard : IExpenseFilterRepository
    {
        public ExpenseFilter? LastFilter { get; private set; }

        private readonly List<Transaction> _transactions;

        public FakeExpenseFilterRepository_ForDashboard(List<Transaction> seed)
        {
            _transactions = seed;
        }

        public Task<List<Transaction>> GetFilteredAsync(int userId, ExpenseFilter filter, CancellationToken ct = default)
        {
            LastFilter = filter;

            var q = _transactions.Where(t => t.UserId == userId);

            if (!string.IsNullOrWhiteSpace(filter.Type) && filter.Type != "All")
                q = q.Where(t => t.Type == filter.Type);

            if (!string.IsNullOrWhiteSpace(filter.Category) && filter.Category != "All")
                q = q.Where(t => t.Category == filter.Category);

            if (filter.From.HasValue)
                q = q.Where(t => t.Date.Date >= filter.From.Value.Date);

            if (filter.To.HasValue)
                q = q.Where(t => t.Date.Date <= filter.To.Value.Date);

            return Task.FromResult(q.ToList());
        }

        public Task<List<CategoryTotalRow>> GetTotalsPerCategoryAsync(int userId, ExpenseFilter filter, CancellationToken ct = default)
        {
            LastFilter = filter;

            var q = _transactions.Where(t => t.UserId == userId);

            if (!string.IsNullOrWhiteSpace(filter.Type) && filter.Type != "All")
                q = q.Where(t => t.Type == filter.Type);

            if (!string.IsNullOrWhiteSpace(filter.Category) && filter.Category != "All")
                q = q.Where(t => t.Category == filter.Category);

            if (filter.From.HasValue)
                q = q.Where(t => t.Date.Date >= filter.From.Value.Date);

            if (filter.To.HasValue)
                q = q.Where(t => t.Date.Date <= filter.To.Value.Date);

            var totals = q
                .GroupBy(t => t.Category)
                .OrderBy(g => g.Key)
                .Select(g => new CategoryTotalRow { Category = g.Key, Total = g.Sum(x => x.Amount) })
                .ToList();

            return Task.FromResult(totals);
        }

        public Task<List<string>> GetDistinctCategoriesAsync(int userId, CancellationToken ct = default)
        {
            var categories = _transactions
                .Where(t => t.UserId == userId)
                .Select(t => t.Category)
                .Distinct()
                .OrderBy(x => x)
                .ToList();

            return Task.FromResult(categories);
        }
    }
}
