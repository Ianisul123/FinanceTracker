using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using BLL.Exceptions;
using DAL;
using Model;

namespace BLL
{
    public sealed class RecurringExpenseService : IRecurringExpenseService
    {
        private readonly IRecurringExpenseRepository _recRepo;
        private readonly ITransactionRepository _txRepo;
        private readonly ISubscriptionService _subscription;

        public RecurringExpenseService(
            IRecurringExpenseRepository recRepo,
            ITransactionRepository txRepo,
            ISubscriptionService subscription)
        {
            _recRepo = recRepo ?? throw new ArgumentNullException(nameof(recRepo));
            _txRepo = txRepo ?? throw new ArgumentNullException(nameof(txRepo));
            _subscription = subscription ?? throw new ArgumentNullException(nameof(subscription));
        }

        public async Task<List<RecurringExpense>> GetAllAsync(int userId, CancellationToken ct = default)
        {
            await EnsurePremiumAsync(userId, ct);
            return await _recRepo.GetByUserAsync(userId, ct);
        }

        public async Task CreateAsync(int userId, string name, decimal amount, string frequency, DateTime? nextDueDate, CancellationToken ct = default)
        {
            await EnsurePremiumAsync(userId, ct);
            Validate(name, amount, frequency);

            var start = (nextDueDate ?? DateTime.Today).Date;

            var r = new RecurringExpense(
                userId,
                name.Trim(),
                amount,
                frequency,
                start);

            var id = await _recRepo.CreateAsync(r, ct);
            if (id <= 0)
                throw new InvalidOperationException("System failed to save recurring expense.");
        }

        public async Task UpdateAsync(int userId, int id, string name, decimal amount, string frequency, DateTime? nextDueDate, CancellationToken ct = default)
        {
            await EnsurePremiumAsync(userId, ct);
            Validate(name, amount, frequency);

            var existing = await _recRepo.GetByIdAsync(id, ct);
            if (existing is null || existing.UserID != userId)
                throw new InvalidOperationException("Recurring expense not found.");

            existing.ApplyChanges(name, amount, frequency, nextDueDate ?? existing.NextDueDate ?? DateTime.Today);

            var ok = await _recRepo.UpdateAsync(existing, ct);
            if (!ok)
                throw new InvalidOperationException("System failed to update recurring expense.");
        }

        public async Task DeleteAsync(int userId, int id, CancellationToken ct = default)
        {
            await EnsurePremiumAsync(userId, ct);

            var ok = await _recRepo.DeleteAsync(id, userId, ct);
            if (!ok)
                throw new InvalidOperationException("Recurring expense not found.");
        }

        public async Task<int> GenerateDueTransactionsAsync(int userId, DateTime today, CancellationToken ct = default)
        {
            await EnsurePremiumAsync(userId, ct);

            var dueList = await _recRepo.GetDueAsync(userId, today.Date, ct);
            var created = 0;

            foreach (var r in dueList)
            {
                var occDate = (r.NextDueDate ?? today.Date).Date;

                while (occDate <= today.Date)
                {
                    var exists = await _txRepo.ExistsAsync(
                        userId,
                        name: r.Name,
                        amount: r.Amount,
                        category: "Recurring",
                        date: occDate,
                        type: "Expense",
                        ct: ct);

                    if (!exists)
                    {
                        var tx = new Transaction(
                            userId,
                            r.Name,
                            r.Amount,
                            "Recurring",
                            occDate,
                            "Expense");

                        await _txRepo.AddAsync(tx, ct);
                        created++;
                    }

                    occDate = RecurringExpense.ComputeNextDueDate(occDate, r.Frequency);
                }

                var next = occDate; 
                await _recRepo.UpdateNextDueDateAsync(r.ID, userId, next, ct);
            }

            return created;
        }

        private static void Validate(string name, decimal amount, string frequency)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Trim().Length is < 1 or > 100)
                throw new ArgumentException("Name must be between 1 and 100 characters.");

            if (amount <= 0)
                throw new ArgumentException("Amount must be positive.");

            var normalized = RecurringExpense.NormalizeFrequency(frequency);
            if (normalized == "Monthly" && !(frequency?.Trim().Equals("Monthly", StringComparison.OrdinalIgnoreCase) ?? false))
            {

                var f = (frequency ?? "").Trim();
                if (!f.Equals("Monthly", StringComparison.OrdinalIgnoreCase))
                    throw new ArgumentException("Frequency must be Daily, Weekly, Monthly, or Every:X (days). Example: Every:10");
            }
        }

        private async Task EnsurePremiumAsync(int userId, CancellationToken ct)
        {
            if (!await _subscription.IsPremiumAsync(userId, ct))
                throw new PremiumRequiredException("Premium subscription required for Recurring Expenses.");
        }
    }
}
