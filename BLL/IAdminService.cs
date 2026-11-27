using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using DAL;

namespace BLL
{
    public interface IAdminService
    {
        Task<List<AdminUserRow>> GetAllUsersAsync(int adminId, CancellationToken ct = default);
        Task UpdateUserPlanAsync(int adminId, int targetUserId, string newPlan, CancellationToken ct = default);
        Task UpdateUserRoleAsync(int adminId, int targetUserId, string newRole, CancellationToken ct = default);
    }
}
