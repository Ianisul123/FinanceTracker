using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Threading;
using System.Threading.Tasks;
using BLL;
using BLL.Exceptions;
using FinanceTracker.Domain.Models;
using FinanceTracker.ViewModels;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Model;

namespace FinanceTracker.Pages
{
    public class SavingsModel : PageModel
    {
        private readonly ISavingsGoalService _savingsService;

        public SavingsModel(ISavingsGoalService savingsService)
        {
            _savingsService = savingsService;
        }

        public List<SavingsGoal> Goals { get; private set; } = new();
        public string? StatusMessage { get; private set; }

        [BindProperty]
        public CreateGoalInputModel CreateGoal { get; set; } = new();

        [BindProperty]
        public AddFundsInputModel AddFunds { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(CancellationToken ct)
        {
            return await LoadAsync(ct);
        }

        public async Task<IActionResult> OnPostCreateAsync(CancellationToken ct)
        {
            try
            {
                var userId = GetCurrentUserId();
                await _savingsService.CreateGoalAsync(userId, CreateGoal.Name, CreateGoal.TargetAmount, CreateGoal.Deadline, ct);
                StatusMessage = "Savings goal created.";
            }
            catch (PremiumRequiredException ex)
            {
                StatusMessage = ex.Message;
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
            }

            return await LoadAsync(ct);
        }

        public async Task<IActionResult> OnPostAddFundsAsync(CancellationToken ct)
        {
            try
            {
                var userId = GetCurrentUserId();
                await _savingsService.AddFundsAsync(userId, AddFunds.GoalId, AddFunds.Amount, ct);
                StatusMessage = "Funds added.";
            }
            catch (PremiumRequiredException ex)
            {
                StatusMessage = ex.Message;
            }
            catch (Exception ex)
            {
                StatusMessage = ex.Message;
            }

            return await LoadAsync(ct);
        }

        private async Task<IActionResult> LoadAsync(CancellationToken ct)
        {
            try
            {
                var userId = GetCurrentUserId();
                Goals = await _savingsService.GetGoalsAsync(userId, ct);
            }
            catch (PremiumRequiredException ex)
            {
                Goals = new();
                StatusMessage ??= ex.Message;
            }

            return Page();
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
