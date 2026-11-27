using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using BLL.Exceptions;
using DAL;

namespace BLL
{
    public sealed class AdminService : IAdminService
    {
        private readonly IAdminRepository _repo;

        public AdminService(IAdminRepository repo)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
        }

        private async Task EnsureAdminAsync(int adminId, CancellationToken ct)
        {
            var role = await _repo.GetRoleAsync(adminId, ct);
            if (!string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
                throw new AdminForbiddenException("Access denied. Admins only.");
        }

        public async Task<List<AdminUserRow>> GetAllUsersAsync(int adminId, CancellationToken ct = default)
        {
            await EnsureAdminAsync(adminId, ct);
            return await _repo.GetAllUsersAsync(ct);
        }

        public async Task UpdateUserPlanAsync(int adminId, int targetUserId, string newPlan, CancellationToken ct = default)
        {
            await EnsureAdminAsync(adminId, ct);

            var user = await _repo.GetUserByIdAsync(targetUserId, ct);
            if (user is null)
                throw new UserNotFoundException("User not found.");

            if (newPlan != "Free" && newPlan != "Premium")
                throw new ArgumentException("Plan must be Free or Premium.");

            DateTime? until = null;
            if (newPlan == "Premium")
                until = DateTime.UtcNow.AddDays(30);

            var ok = await _repo.UpdatePlanAsync(targetUserId, newPlan, until, ct);
            if (!ok)
                throw new InvalidOperationException("System failed to update subscription.");
        }

        public async Task UpdateUserRoleAsync(int adminId, int targetUserId, string newRole, CancellationToken ct = default)
        {
            await EnsureAdminAsync(adminId, ct);

            var user = await _repo.GetUserByIdAsync(targetUserId, ct);
            if (user is null)
                throw new UserNotFoundException("User not found.");

            if (string.Equals(user.Role, "Admin", StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(newRole, "Admin", StringComparison.OrdinalIgnoreCase) &&
                targetUserId != adminId)
            {
                throw new UnauthorizedRoleChangeException("Unauthorized role change.");
            }

            if (newRole != "User" && newRole != "Admin")
                throw new ArgumentException("Role must be User or Admin.");

            var ok = await _repo.UpdateRoleAsync(targetUserId, newRole, ct);
            if (!ok)
                throw new InvalidOperationException("System failed to update role.");
        }
    }
}
