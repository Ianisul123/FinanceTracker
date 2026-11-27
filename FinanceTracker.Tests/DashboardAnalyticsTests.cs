using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using BLL;
using DAL;
using FinanceTracker.Tests.Fakes;
using Model;
using Xunit;

namespace FinanceTracker.Tests
{
    public class DashboardAnalyticsTests
    {
        [Fact]
        public async Task GetExpenseTotalsPerCategoryAsync_ReturnsOnlyExpenses_GroupedByCategory()
        {
            var userId = 1;

            var tx = new List<Transaction>
            {
                new Transaction(userId, "Salary", 2000m, "Job", DateTime.Today, "Income"),
                new Transaction(userId, "Food 1", 10m, "Food", DateTime.Today, "Expense"),
                new Transaction(userId, "Food 2", 15m, "Food", DateTime.Today, "Expense"),
                new Transaction(userId, "Gym", 25m, "Health", DateTime.Today, "Expense"),
                new Transaction(99, "Other user exp", 999m, "Food", DateTime.Today, "Expense"),
            };

            ITransactionRepository dummyTxRepo = new DummyTransactionRepository();
            var fakeExpenseRepo = new FakeExpenseFilterRepository_ForDashboard(tx);

            var service = new TransactionService(dummyTxRepo, fakeExpenseRepo);

            var result = await service.GetExpenseTotalsPerCategoryAsync(userId);

            Assert.NotNull(result);
            Assert.Equal(2, result.Count);

            var food = result.Single(x => x.Category == "Food");
            Assert.Equal(25m, food.Total);

            var health = result.Single(x => x.Category == "Health");
            Assert.Equal(25m, health.Total);

            Assert.NotNull(fakeExpenseRepo.LastFilter);
            Assert.Equal("Expense", fakeExpenseRepo.LastFilter!.Type);
        }

        [Fact]
        public async Task GetExpenseTotalsPerCategoryAsync_WhenNoExpenses_ReturnsEmptyList()
        {
            var userId = 1;

            var tx = new List<Transaction>
            {
                new Transaction(userId, "Salary", 1000m, "Job", DateTime.Today, "Income"),
                new Transaction(userId, "Bonus", 200m, "Job", DateTime.Today, "Income"),
            };

            ITransactionRepository dummyTxRepo = new DummyTransactionRepository();
            var fakeExpenseRepo = new FakeExpenseFilterRepository_ForDashboard(tx);

            var service = new TransactionService(dummyTxRepo, fakeExpenseRepo);

            var result = await service.GetExpenseTotalsPerCategoryAsync(userId);

            Assert.NotNull(result);
            Assert.Empty(result);
        }

        private sealed class DummyTransactionRepository : ITransactionRepository
        {
            public Task AddAsync(Transaction t, System.Threading.CancellationToken ct = default) => Task.CompletedTask;
            public Task UpdateAsync(Transaction t, System.Threading.CancellationToken ct = default) => Task.CompletedTask;
            public Task DeleteAsync(int id, int userId, System.Threading.CancellationToken ct = default) => Task.CompletedTask;
            public Task<Transaction?> GetByIdAsync(int id, int userId, System.Threading.CancellationToken ct = default) => Task.FromResult<Transaction?>(null);
            public Task<List<Transaction>> GetByUserAsync(int userId, System.Threading.CancellationToken ct = default) => Task.FromResult(new List<Transaction>());
            public Task<bool> ExistsAsync(int userId, string name, decimal amount, string category, DateTime date, string type, System.Threading.CancellationToken ct = default) => Task.FromResult(false);
        }
    }
}
