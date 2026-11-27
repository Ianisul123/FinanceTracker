using System;
using System.Threading;
using System.Threading.Tasks;
using BLL;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using FinanceTracker.ViewModels;

namespace FinanceTracker.Pages
{
    public class EditTransactionModel : PageModel
    {
        private readonly ITransactionService _service;

        public EditTransactionModel(ITransactionService service)
        {
            _service = service;
        }

        [BindProperty]
        public EditTransactionInputModel Input { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id, CancellationToken ct)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId is null)
                return Unauthorized();

            var tx = await _service.GetByIdAsync(id, userId.Value, ct);

            if (tx is null)
                return NotFound();

            Input = new EditTransactionInputModel
            {
                Id = tx.Id,
                Name = tx.Name,
                Amount = tx.Amount,
                Category = tx.Category,
                Date = tx.Date,
                Type = tx.Type
            };

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(CancellationToken ct)
        {
            var userId = HttpContext.Session.GetInt32("UserId");

            if (userId is null)
                return Unauthorized();

            var existing = await _service.GetByIdAsync(
                Input.Id, userId.Value, ct);

            if (existing is null)
                return NotFound();

            if (!ModelState.IsValid)
                return Page();

            try
            {
                await _service.UpdateAsync(
                    Input.Id,
                    userId.Value,
                    Input.Name,
                    Input.Amount,
                    Input.Category,
                    Input.Date,
                    Input.Type,
                    ct);
            }
            catch (InvalidOperationException)
            {
                return NotFound();
            }

            return RedirectToPage("/Transactions");
        }
    }
}