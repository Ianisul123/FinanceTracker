using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Http;

namespace FinanceTracker.Pages
{
    public class IndexModel : PageModel
    {
        public string? UserName { get; set; }

        public IActionResult OnGet()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId is null)
            {
                return RedirectToPage("/Login");
            }

            UserName = HttpContext.Session.GetString("UserName");
            return Page();
        }
    }
}
