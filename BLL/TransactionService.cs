using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DAL;
using Model;
using DAL.Filtering;
using BLL.DTOs;

namespace BLL
{
    public sealed class TransactionService : ITransactionService
    {
        private readonly ITransactionRepository _repo;
        private readonly IExpenseFilterRepository _expenseFilterRepo;

        public TransactionService(ITransactionRepository repo, IExpenseFilterRepository expenseFilterRepo)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
            _expenseFilterRepo = expenseFilterRepo ?? throw new ArgumentNullException(nameof(expenseFilterRepo));
        }
        public async Task AddAsync(int userId, string name, decimal amount,
                                   string category, DateTime date, string type,
                                   CancellationToken ct = default)
        {
            ValidateInputs(name, amount, type);

            var t = new Transaction(
                userId,
                name.Trim(),
                amount,
                category.Trim(),
                date,
                type);

            await _repo.AddAsync(t, ct);
        }

        public async Task UpdateAsync(int id, int userId, string name, decimal amount,
                                      string category, DateTime date, string type,
                                      CancellationToken ct = default)
        {
            ValidateInputs(name, amount, type);

var existing = await _repo.GetByIdAsync(id, userId, ct);
            if (existing is null)
                throw new InvalidOperationException("Transaction not found.");

            if (existing.UserId != userId)
                throw new InvalidOperationException("You cannot edit this transaction.");

            existing.ApplyChanges(
                name.Trim(),
                amount,
                category.Trim(),
                date,
                type);

            await _repo.UpdateAsync(existing, ct);
        }

        public async Task DeleteAsync(int id, int userId,
                              CancellationToken ct = default)
{
    var existing = await _repo.GetByIdAsync(id, userId, ct);

    if (existing is null || existing.UserId != userId)
        throw new InvalidOperationException("Transaction not found.");

    await _repo.DeleteAsync(id, userId, ct);
}

        public Task<List<Transaction>> GetForUserAsync(int userId, CancellationToken ct = default)
        {
            return _repo.GetByUserAsync(userId, ct);
        }
       public async Task<Transaction?> GetByIdAsync(int id, int userId,
                                            CancellationToken ct = default)
{
    var existing = await _repo.GetByIdAsync(id, userId, ct);

    if (existing is null || existing.UserId != userId)
        return null;

    return existing;
}
        public async Task<FilteredExpensesResult> GetFilteredExpensesAsync(int userId, ExpenseFilter filter, CancellationToken ct = default)
        {
            if (filter.From.HasValue && filter.To.HasValue && filter.From > filter.To)
                throw new ArgumentException("From date cannot be after To date.");

            var tx = await _expenseFilterRepo.GetFilteredAsync(userId, filter, ct);
            var totals = await _expenseFilterRepo.GetTotalsPerCategoryAsync(userId, filter, ct);
            var categories = await _expenseFilterRepo.GetDistinctCategoriesAsync(userId, ct);

            return new FilteredExpensesResult
            {
                Transactions = tx,
                TotalsPerCategory = totals,
                AvailableCategories = categories
            };
        }
        private static void ValidateInputs(string name, decimal amount, string type)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Trim().Length is < 1 or > 100)
                throw new ArgumentException("Name must be between 1 and 100 characters.");

            if (amount <= 0)
                throw new ArgumentException("Amount must be positive.");

            if (type != "Income" && type != "Expense")
                throw new ArgumentException("Type must be Income or Expense.");
        }
        public Task<List<CategoryTotalRow>> GetExpenseTotalsPerCategoryAsync(int userId, CancellationToken ct = default)
        {
            var filter = new ExpenseFilter
            {
                Type = "Expense",
                Category = "All",
                From = null,
                To = null
            };

            return _expenseFilterRepo.GetTotalsPerCategoryAsync(userId, filter, ct);
        }
    }
}
