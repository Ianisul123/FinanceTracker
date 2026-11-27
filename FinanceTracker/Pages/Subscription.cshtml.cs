using BLL;
using BLL.Exceptions;
using FinanceTracker.Domain.Models.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Model;

namespace FinanceTracker.Pages
{
    public class SubscriptionModel : PageModel
    {
        private readonly ISubscriptionService _subscriptionService;

        public SubscriptionModel(ISubscriptionService subscriptionService)
        {
            _subscriptionService = subscriptionService;
        }

        public SubscriptionPlan CurrentPlan { get; private set; } = SubscriptionPlan.Free;
        public DateTime? PremiumUntil { get; private set; }

        [TempData]
        public string? StatusMessage { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId is null)
                return RedirectToPage("/Login");
            CurrentPlan = await _subscriptionService.GetPlanAsync(userId.Value);
            PremiumUntil = await _subscriptionService.GetPremiumUntilAsync(userId.Value);

            return Page();
        }

        public async Task<IActionResult> OnPostUpgradeAsync()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId is null)
                return RedirectToPage("/Login");

            try
            {
                await _subscriptionService.UpgradeToPremiumAsync(userId.Value);
                StatusMessage = "✅ Upgrade successful! Your plan is now Premium.";
                return RedirectToPage("/Dashboard");
            }
            catch (PaymentFailedException ex)
            {
                StatusMessage = ex.Message;
                return RedirectToPage("/Subscription");
            }

        }

        public IActionResult OnPostCancelAsync()
        {
            StatusMessage = "Upgrade cancelled. You remain on the Free plan.";
            return RedirectToPage("/Dashboard");
        }
    }
}
