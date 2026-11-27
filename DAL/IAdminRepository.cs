using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace DAL
{
    public interface IAdminRepository
    {
        Task<List<AdminUserRow>> GetAllUsersAsync(CancellationToken ct = default);
        Task<AdminUserRow?> GetUserByIdAsync(int userId, CancellationToken ct = default);

        Task<string?> GetRoleAsync(int userId, CancellationToken ct = default);

        Task<bool> UpdatePlanAsync(int userId, string plan, DateTime? premiumUntilUtc, CancellationToken ct = default);
        Task<bool> UpdateRoleAsync(int userId, string role, CancellationToken ct = default);
    }
}
