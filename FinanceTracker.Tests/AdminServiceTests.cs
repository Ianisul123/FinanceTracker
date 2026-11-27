using System;
using System.Linq;
using System.Threading.Tasks;
using BLL;
using BLL.Exceptions;
using DAL;
using FinanceTracker.Tests.Fakes;
using Xunit;

namespace FinanceTracker.Tests
{
    public sealed class AdminServiceTests
    {
        private static FakeAdminRepository CreateRepoWithUsers()
        {
            var repo = new FakeAdminRepository();

            repo.Users.Add(new AdminUserRow(
                Id: 1,
                Name: "AdminA",
                Email: "admin@x.com",
                Plan: "Free",
                PremiumUntil: null,
                Role: "Admin"));

            repo.Users.Add(new AdminUserRow(
                Id: 2,
                Name: "UserB",
                Email: "user@x.com",
                Plan: "Free",
                PremiumUntil: null,
                Role: "User"));

            repo.Users.Add(new AdminUserRow(
                Id: 3,
                Name: "AdminB",
                Email: "adminb@x.com",
                Plan: "Free",
                PremiumUntil: null,
                Role: "Admin"));

            return repo;
        }

        [Fact]
        public async Task GetAllUsersAsync_WhenCallerIsAdmin_ReturnsUsers()
        {
            var repo = CreateRepoWithUsers();
            var sut = new AdminService(repo);

            var users = await sut.GetAllUsersAsync(adminId: 1);

            Assert.NotNull(users);
            Assert.True(users.Count >= 3);
            Assert.Contains(users, u => u.Email == "user@x.com");
        }

        [Fact]
        public async Task GetAllUsersAsync_WhenCallerIsNotAdmin_ThrowsAdminForbidden()
        {
            var repo = CreateRepoWithUsers();
            var sut = new AdminService(repo);

            await Assert.ThrowsAsync<AdminForbiddenException>(() =>
                sut.GetAllUsersAsync(adminId: 2));
        }

        [Fact]
        public async Task UpdateUserPlanAsync_WhenTargetUserNotFound_ThrowsUserNotFound()
        {
            var repo = CreateRepoWithUsers();
            var sut = new AdminService(repo);

            await Assert.ThrowsAsync<UserNotFoundException>(() =>
                sut.UpdateUserPlanAsync(adminId: 1, targetUserId: 999, newPlan: "Premium"));
        }

        [Fact]
        public async Task UpdateUserPlanAsync_WhenPlanIsPremium_SetsPremiumUntilAndUpdatesRepo()
        {
            var repo = CreateRepoWithUsers();
            var sut = new AdminService(repo);

            await sut.UpdateUserPlanAsync(adminId: 1, targetUserId: 2, newPlan: "Premium");

            var updated = repo.Users.Single(u => u.Id == 2);

            Assert.Equal("Premium", updated.Plan);
            Assert.NotNull(updated.PremiumUntil);

            Assert.True(updated.PremiumUntil!.Value > DateTime.UtcNow);

            Assert.Equal(1, repo.UpdatePlanCalls);
            Assert.Equal(1, repo.SetPremiumCalls);
        }

        [Fact]
        public async Task UpdateUserPlanAsync_WhenPlanIsFree_ClearsPremiumUntil()
        {
            var repo = CreateRepoWithUsers();

            repo.Users[1] = repo.Users[1] with { Plan = "Premium", PremiumUntil = DateTime.UtcNow.AddDays(10) };

            var sut = new AdminService(repo);

            await sut.UpdateUserPlanAsync(adminId: 1, targetUserId: 2, newPlan: "Free");

            var updated = repo.Users.Single(u => u.Id == 2);
            Assert.Equal("Free", updated.Plan);
            Assert.Null(updated.PremiumUntil);
            Assert.Equal(1, repo.SetFreeCalls);
        }

        [Fact]
        public async Task UpdateUserRoleAsync_WhenDowngradingAnotherAdmin_ThrowsUnauthorizedRoleChange()
        {
            var repo = CreateRepoWithUsers();
            var sut = new AdminService(repo);

            var ex = await Assert.ThrowsAsync<UnauthorizedRoleChangeException>(() =>
                sut.UpdateUserRoleAsync(adminId: 1, targetUserId: 3, newRole: "User"));

            Assert.Contains("Unauthorized", ex.Message, StringComparison.OrdinalIgnoreCase);

            Assert.Equal(0, repo.UpdateRoleCalls);
        }

        [Fact]
        public async Task UpdateUserRoleAsync_WhenPromotingUserToAdmin_UpdatesRole()
        {
            var repo = CreateRepoWithUsers();
            var sut = new AdminService(repo);

            await sut.UpdateUserRoleAsync(adminId: 1, targetUserId: 2, newRole: "Admin");

            var updated = repo.Users.Single(u => u.Id == 2);
            Assert.Equal("Admin", updated.Role);
            Assert.Equal(1, repo.UpdateRoleCalls);
        }

        [Fact]
        public async Task UpdateUserRoleAsync_WhenTargetUserNotFound_ThrowsUserNotFound()
        {
            var repo = CreateRepoWithUsers();
            var sut = new AdminService(repo);

            await Assert.ThrowsAsync<UserNotFoundException>(() =>
                sut.UpdateUserRoleAsync(adminId: 1, targetUserId: 999, newRole: "Admin"));
        }

        [Fact]
        public async Task UpdateUserPlanAsync_WhenRepositoryFails_ThrowsUpdateFailed()
        {
            var repo = CreateRepoWithUsers();
            repo.ForceUpdateFail = true;

            var sut = new AdminService(repo);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                sut.UpdateUserPlanAsync(adminId: 1, targetUserId: 2, newPlan: "Premium"));
        }
    }
}
