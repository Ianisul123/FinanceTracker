using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using BLL;
using DAL.Filtering;
using FinanceTracker.Domain.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FinanceTracker.Pages
{
    public class DashboardModel : PageModel
    {
        private readonly ITransactionService _transactions;
        private readonly ISavingsGoalService _savings;

        public DashboardModel(ITransactionService transactions, ISavingsGoalService savings)
        {
            _transactions = transactions ?? throw new ArgumentNullException(nameof(transactions));
            _savings = savings ?? throw new ArgumentNullException(nameof(savings));
        }

        public decimal TotalIncome { get; private set; }
        public decimal TotalExpenses { get; private set; }
        public decimal NetBalance { get; private set; }

        public bool IsOverspending => TotalExpenses > TotalIncome;

        public List<SavingsGoal> Goals { get; private set; } = new();
        public List<CategoryTotalRow> ExpenseByCategory { get; private set; } = new();

        public string? StatusMessage { get; private set; }

        public async Task OnGetAsync(CancellationToken ct)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId is null)
                return;

            try
            {
                var list = await _transactions.GetForUserAsync(userId.Value, ct);

                TotalIncome = list.Where(t => t.Type == "Income").Sum(t => t.Amount);
                TotalExpenses = list.Where(t => t.Type == "Expense").Sum(t => t.Amount);
                NetBalance = TotalIncome - TotalExpenses;

                try
                {
                    Goals = await _savings.GetGoalsAsync(userId.Value, ct);
                }
                catch
                {
                    Goals = new();
                }

                try
                {
                    ExpenseByCategory = await _transactions.GetExpenseTotalsPerCategoryAsync(userId.Value, ct);
                }
                catch
                {
                    ExpenseByCategory = new();
                }
            }
            catch
            {
                StatusMessage = "Dashboard failed to load. Please refresh and try again.";
            }
        }
    }
}
