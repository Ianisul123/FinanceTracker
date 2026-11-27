using System.Collections.Generic;
using System.Threading.Tasks;
using BLL;
using BLL.Exceptions;
using DAL;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace FinanceTracker.Pages.Admin
{
    public class UsersModel : PageModel
    {
        private readonly IAdminService _adminService;

        public UsersModel(IAdminService adminService)
        {
            _adminService = adminService;
        }

        public List<AdminUserRow> Users { get; private set; } = new();

        [TempData]
        public string? StatusMessage { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var adminId = HttpContext.Session.GetInt32("UserId");
            var role = HttpContext.Session.GetString("UserRole");

            if (adminId is null) return RedirectToPage("/Login");
            if (role != "Admin") return RedirectToPage("/Dashboard");

            try
            {
                Users = await _adminService.GetAllUsersAsync(adminId.Value);
                return Page();
            }
            catch (AdminForbiddenException ex)
            {
                StatusMessage = ex.Message;
                return RedirectToPage("/Dashboard");
            }
        }

        public async Task<IActionResult> OnPostUpdateAsync(int targetUserId, string plan, string role)
        {
            var adminId = HttpContext.Session.GetInt32("UserId");
            var adminRole = HttpContext.Session.GetString("UserRole");

            if (adminId is null) return RedirectToPage("/Login");
            if (adminRole != "Admin") return RedirectToPage("/Dashboard");

            try
            {
                await _adminService.UpdateUserPlanAsync(adminId.Value, targetUserId, plan);
                await _adminService.UpdateUserRoleAsync(adminId.Value, targetUserId, role);

                StatusMessage = "✅ User updated successfully.";
                return RedirectToPage();
            }
            catch (UserNotFoundException ex)
            {
                StatusMessage = ex.Message;
                return RedirectToPage();
            }
            catch (UnauthorizedRoleChangeException ex)
            {
                StatusMessage = ex.Message;
                return RedirectToPage();
            }
            catch (System.Exception ex)
            {
                StatusMessage = "❌ Update failed: " + ex.Message;
                return RedirectToPage();
            }
        }
    }
}
