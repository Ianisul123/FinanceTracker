using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading;
using System.Threading.Tasks;
using BLL;
using DAL.Filtering;
using FinanceTracker.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Model;

namespace FinanceTracker.Pages
{
    public class TransactionsModel : PageModel
    {
        private readonly ITransactionService _transactionService;
        private readonly IRecurringExpenseService _recurringService;

        public TransactionsModel(ITransactionService transactionService, IRecurringExpenseService recurringService)
        {
            _transactionService = transactionService;
            _recurringService = recurringService;
        }


        public List<Transaction> RecentTransactions { get; private set; } = new();
        public List<CategoryTotalRow> TotalsPerCategory { get; private set; } = new();
        public List<SelectListItem> CategoryOptions { get; private set; } = new();

        [BindProperty]
        public TransactionInputModel Input { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? Category { get; set; } = "All";

        [BindProperty(SupportsGet = true)]
        public string? Type { get; set; } = "All";

        [BindProperty(SupportsGet = true)]
        [DataType(DataType.Date)]
        public DateTime? From { get; set; }

        [BindProperty(SupportsGet = true)]
        [DataType(DataType.Date)]
        public DateTime? To { get; set; }

        public async Task OnGetAsync(CancellationToken ct)
        {
            var userId = GetCurrentUserId();

            try
            {
                await _recurringService.GenerateDueTransactionsAsync(userId, DateTime.Today, ct);
            }
            catch
            {
            }

            await LoadFilteredAsync(ct);
        }



        public async Task<IActionResult> OnPostDeleteAsync(int id, CancellationToken ct)
{
    var userId = HttpContext.Session.GetInt32("UserId");

    if (userId is null)
        return Unauthorized();

    try
    {
        await _transactionService.DeleteAsync(id, userId.Value, ct);
    }
    catch (InvalidOperationException)
    {
        return NotFound();
    }

    return RedirectToPage(new { Category, Type, From, To });
}

        public async Task<IActionResult> OnPostAddAsync(CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                await LoadFilteredAsync(ct);
                return Page();
            }

            var userId = GetCurrentUserId();

            await _transactionService.AddAsync(
                userId,
                Input.Name,
                Input.Amount,
                Input.Category,
                Input.Date,
                Input.Type,
                ct);

            return RedirectToPage(new { Category, Type, From, To });
        }

        private async Task LoadFilteredAsync(CancellationToken ct)
        {
            var userId = GetCurrentUserId();
            var filter = new ExpenseFilter
            {
                Category = Category,
                Type = Type,
                From = From,
                To = To
            };

            var result = await _transactionService.GetFilteredExpensesAsync(userId, filter, ct);

            RecentTransactions = result.Transactions;
            TotalsPerCategory = result.TotalsPerCategory;

            CategoryOptions = new List<SelectListItem> { new SelectListItem("All", "All", Category == "All") };
            foreach (var c in result.AvailableCategories)
                CategoryOptions.Add(new SelectListItem(c, c, c == Category));
        }


        private int GetCurrentUserId()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId is null)
                throw new InvalidOperationException("User is not logged in.");

            return userId.Value;
        }
    }
}
