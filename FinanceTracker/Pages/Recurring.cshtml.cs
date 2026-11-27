using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading;
using System.Threading.Tasks;
using BLL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Model;

namespace FinanceTracker.Pages
{
    public class RecurringModel : PageModel
    {
        private readonly ISubscriptionService _subscriptionService;
        private readonly IRecurringExpenseService _recurringService;

        public RecurringModel(ISubscriptionService subscriptionService, IRecurringExpenseService recurringService)
        {
            _subscriptionService = subscriptionService;
            _recurringService = recurringService;
        }

        public List<RecurringExpense> Recurring { get; private set; } = new();

        [TempData]
        public string? StatusMessage { get; set; }

        [BindProperty]
        public RecurringInputModel Input { get; set; } = new();

        public sealed class RecurringInputModel
        {
            [Required]
            [StringLength(100, MinimumLength = 1)]
            public string Name { get; set; } = "";

            [Range(0.01, 9999999)]
            public decimal Amount { get; set; }

            [Required]
            [StringLength(100)]
            public string Frequency { get; set; } = "Monthly";

            [DataType(DataType.Date)]
            public DateTime? NextDueDate { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(CancellationToken ct)
        {
            var userId = GetCurrentUserIdOrRedirect();
            if (userId == null) return RedirectToPage("/Login");

            if (!await _subscriptionService.IsPremiumAsync(userId.Value, ct))
                return RedirectToPage("/Subscription");

            await LoadAsync(userId.Value, ct);
            return Page();
        }

        public async Task<IActionResult> OnPostCreateAsync(CancellationToken ct)
        {
            var userId = GetCurrentUserIdOrRedirect();
            if (userId == null) return RedirectToPage("/Login");

            if (!await _subscriptionService.IsPremiumAsync(userId.Value, ct))
                return RedirectToPage("/Subscription");

            if (!ModelState.IsValid)
            {
                await LoadAsync(userId.Value, ct);
                return Page();
            }

            try
            {
                await _recurringService.CreateAsync(
                    userId: userId.Value,
                    name: Input.Name,
                    amount: Input.Amount,
                    frequency: Input.Frequency,
                    nextDueDate: Input.NextDueDate,
                    ct: ct);

                StatusMessage = "Recurring expense created.";
                return RedirectToPage(); 
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
                await LoadAsync(userId.Value, ct);
                return Page();
            }
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id, CancellationToken ct)
        {
            var userId = GetCurrentUserIdOrRedirect();
            if (userId == null) return RedirectToPage("/Login");

            if (!await _subscriptionService.IsPremiumAsync(userId.Value, ct))
                return RedirectToPage("/Subscription");

            try
            {
                await _recurringService.DeleteAsync(userId.Value, id, ct);
                StatusMessage = "Recurring expense deleted.";
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
            }

            return RedirectToPage();
        }

        private async Task LoadAsync(int userId, CancellationToken ct)
        {
            Recurring = await _recurringService.GetAllAsync(userId, ct);
        }

        private int? GetCurrentUserIdOrRedirect()
        {
            return HttpContext.Session.GetInt32("UserId");
        }
    }
}
