using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using DAL;

namespace FinanceTracker.Tests.Fakes
{
    public sealed class FakeAdminRepository : IAdminRepository
    {
        public List<AdminUserRow> Users { get; } = new();

        public int UpdatePlanCalls { get; private set; }
        public int UpdateRoleCalls { get; private set; }
        public int SetPremiumCalls { get; private set; }
        public int SetFreeCalls { get; private set; }

        public bool ForceUpdateFail { get; set; } = false;

        public Task<List<AdminUserRow>> GetAllUsersAsync(CancellationToken ct = default)
            => Task.FromResult(Users.ToList());

        public Task<AdminUserRow?> GetUserByIdAsync(int userId, CancellationToken ct = default)
            => Task.FromResult(Users.FirstOrDefault(u => u.Id == userId));

        public Task<string?> GetRoleAsync(int userId, CancellationToken ct = default)
        {
            var role = Users.FirstOrDefault(u => u.Id == userId)?.Role;
            return Task.FromResult(role);
        }

        public Task<bool> UpdatePlanAsync(int userId, string plan, DateTime? premiumUntilUtc, CancellationToken ct = default)
        {
            UpdatePlanCalls++;

            if (ForceUpdateFail) return Task.FromResult(false);

            var idx = Users.FindIndex(u => u.Id == userId);
            if (idx < 0) return Task.FromResult(false);

            if (plan == "Premium") SetPremiumCalls++;
            if (plan == "Free") SetFreeCalls++;

            var old = Users[idx];
            Users[idx] = old with { Plan = plan, PremiumUntil = premiumUntilUtc };

            return Task.FromResult(true);
        }

        public Task<bool> UpdateRoleAsync(int userId, string role, CancellationToken ct = default)
        {
            UpdateRoleCalls++;

            if (ForceUpdateFail) return Task.FromResult(false);

            var idx = Users.FindIndex(u => u.Id == userId);
            if (idx < 0) return Task.FromResult(false);

            var old = Users[idx];
            Users[idx] = old with { Role = role };

            return Task.FromResult(true);
        }
    }
}
