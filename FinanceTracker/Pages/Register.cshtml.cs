using System.ComponentModel.DataAnnotations;
using BLL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FinanceTracker.Pages
{
    public class RegisterModel : PageModel
    {
        private readonly IUserService _service;
        public RegisterModel(IUserService service) => _service = service;

        [BindProperty]
        [Required]
        [StringLength(50, ErrorMessage = "Name must be between 1 and 50 characters.")]
        public string Name { get; set; } = "";

        [BindProperty]
        [Required]
        [EmailAddress(ErrorMessage = "Invalid email format.")] 
        [StringLength(254)]
        public string Email { get; set; } = "";

        [BindProperty]
        [Required]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters.")] 
        [DataType(DataType.Password)]
        [RegularExpression(@"^(?=.*[A-Z])(?=.*\d).+$",
            ErrorMessage = "Password must contain at least one uppercase letter and one number.")]
        public string Password { get; set; } = "";

        public void OnGet() { }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
                return Page();

            try
            {
                await _service.RegisterUserAsync(Name, Email, Password);
                TempData["Success"] = "Registration successful!";
                return RedirectToPage("/Login");
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);
                return Page();
            }
        }
    }
}
