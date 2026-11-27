using System;
using System.Linq;
using System.Threading.Tasks;
using BLL;
using BLL.Exceptions;
using FinanceTracker.Tests.Fakes;
using Xunit;
using FinanceTracker.Domain.Models;

namespace FinanceTracker.Tests
{
    public sealed class SavingsGoalServiceTests
    {
        [Fact]
        public async Task GetGoalsAsync_WhenPremium_ReturnsGoals()
        {
            var repo = new FakeSavingsGoalRepository();
            var subs = new FakeSubscriptionService { IsPremium = true };
            var sut = new SavingsGoalService(repo, subs);

            await repo.CreateAsync(new SavingsGoal(1, 100m, DateTime.Today.AddDays(10), "A"));
            await repo.CreateAsync(new SavingsGoal(1, 200m, DateTime.Today.AddDays(20), "B"));
            await repo.CreateAsync(new SavingsGoal(99, 999m, DateTime.Today.AddDays(1), "Other"));

            var goals = await sut.GetGoalsAsync(userId: 1);

            Assert.Equal(2, goals.Count);
            Assert.All(goals, g => Assert.Equal(1, g.UserID));
            Assert.Equal(1, repo.GetByUserCalls);
        }

        [Fact]
        public async Task GetGoalsAsync_WhenNotPremium_ThrowsPremiumRequired()
        {
            var repo = new FakeSavingsGoalRepository();
            var subs = new FakeSubscriptionService { IsPremium = false };
            var sut = new SavingsGoalService(repo, subs);

            await Assert.ThrowsAsync<PremiumRequiredException>(() =>
                sut.GetGoalsAsync(userId: 1));
        }

        [Fact]
        public async Task CreateGoalAsync_WhenPremium_ValidData_CreatesGoal()
        {
            var repo = new FakeSavingsGoalRepository();
            var subs = new FakeSubscriptionService { IsPremium = true };
            var sut = new SavingsGoalService(repo, subs);

            await sut.CreateGoalAsync(
                userId: 1,
                name: "New Laptop",
                targetAmount: 1500m,
                deadline: DateTime.Today.AddDays(30));

            Assert.Equal(1, repo.CreateCalls);
            Assert.Single(repo.Goals);

            var g = repo.Goals.Single();
            Assert.Equal(1, g.UserID);
            Assert.Equal("New Laptop", g.Name);
            Assert.Equal(1500m, g.TargetAmount);
            Assert.Equal(0m, g.CurrentAmount);
        }

        [Fact]
        public async Task CreateGoalAsync_WhenNotPremium_ThrowsPremiumRequired()
        {
            var repo = new FakeSavingsGoalRepository();
            var subs = new FakeSubscriptionService { IsPremium = false };
            var sut = new SavingsGoalService(repo, subs);

            await Assert.ThrowsAsync<PremiumRequiredException>(() =>
                sut.CreateGoalAsync(
                    userId: 1,
                    name: "Goal",
                    targetAmount: 100m,
                    deadline: DateTime.Today.AddDays(10)));

            Assert.Equal(0, repo.CreateCalls);
        }

        [Fact]
        public async Task CreateGoalAsync_Throws_WhenNameInvalid()
        {
            var repo = new FakeSavingsGoalRepository();
            var subs = new FakeSubscriptionService { IsPremium = true };
            var sut = new SavingsGoalService(repo, subs);

            await Assert.ThrowsAsync<ArgumentException>(() =>
                sut.CreateGoalAsync(
                    userId: 1,
                    name: "  ",
                    targetAmount: 100m,
                    deadline: DateTime.Today.AddDays(10)));

            Assert.Equal(0, repo.CreateCalls);
        }

        [Fact]
        public async Task CreateGoalAsync_Throws_WhenTargetNotPositive()
        {
            var repo = new FakeSavingsGoalRepository();
            var subs = new FakeSubscriptionService { IsPremium = true };
            var sut = new SavingsGoalService(repo, subs);

            await Assert.ThrowsAsync<ArgumentException>(() =>
                sut.CreateGoalAsync(
                    userId: 1,
                    name: "Goal",
                    targetAmount: 0m,
                    deadline: DateTime.Today.AddDays(10)));

            Assert.Equal(0, repo.CreateCalls);
        }

        [Fact]
        public async Task CreateGoalAsync_Throws_WhenDeadlineInPast()
        {
            var repo = new FakeSavingsGoalRepository();
            var subs = new FakeSubscriptionService { IsPremium = true };
            var sut = new SavingsGoalService(repo, subs);

            await Assert.ThrowsAsync<ArgumentException>(() =>
                sut.CreateGoalAsync(
                    userId: 1,
                    name: "Goal",
                    targetAmount: 100m,
                    deadline: DateTime.Today.AddDays(-1)));

            Assert.Equal(0, repo.CreateCalls);
        }

        [Fact]
        public async Task CreateGoalAsync_WhenRepoReturnsInvalidId_ThrowsSaveFailed()
        {
            var repo = new FakeSavingsGoalRepository { ForceCreateFail = true };
            var subs = new FakeSubscriptionService { IsPremium = true };
            var sut = new SavingsGoalService(repo, subs);

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                sut.CreateGoalAsync(
                    userId: 1,
                    name: "Goal",
                    targetAmount: 100m,
                    deadline: DateTime.Today.AddDays(10)));

            Assert.Contains("failed to save", ex.Message, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task AddFundsAsync_WhenPremium_AddsFunds()
        {
            var repo = new FakeSavingsGoalRepository();
            var subs = new FakeSubscriptionService { IsPremium = true };
            var sut = new SavingsGoalService(repo, subs);

            var goal = new SavingsGoal(1, 1000m, DateTime.Today.AddDays(20), "Phone");
            var id = await repo.CreateAsync(goal);

            await sut.AddFundsAsync(userId: 1, goalId: id, amount: 100m);

            var updated = repo.Goals.Single(x => x.ID == id);
            Assert.Equal(100m, updated.CurrentAmount);
            Assert.False(updated.IsCompleted);
            Assert.Equal(1, repo.AddFundsCalls);
        }

        [Fact]
        public async Task AddFundsAsync_WhenNotPremium_ThrowsPremiumRequired()
        {
            var repo = new FakeSavingsGoalRepository();
            var subs = new FakeSubscriptionService { IsPremium = false };
            var sut = new SavingsGoalService(repo, subs);

            await Assert.ThrowsAsync<PremiumRequiredException>(() =>
                sut.AddFundsAsync(userId: 1, goalId: 1, amount: 50m));
        }

        [Fact]
        public async Task AddFundsAsync_Throws_WhenAmountNotPositive()
        {
            var repo = new FakeSavingsGoalRepository();
            var subs = new FakeSubscriptionService { IsPremium = true };
            var sut = new SavingsGoalService(repo, subs);

            await Assert.ThrowsAsync<ArgumentException>(() =>
                sut.AddFundsAsync(userId: 1, goalId: 1, amount: 0m));
        }

        [Fact]
        public async Task AddFundsAsync_Throws_WhenGoalNotFoundOrNotOwned()
        {
            var repo = new FakeSavingsGoalRepository();
            var subs = new FakeSubscriptionService { IsPremium = true };
            var sut = new SavingsGoalService(repo, subs);

            var id = await repo.CreateAsync(new SavingsGoal(99, 100m, DateTime.Today.AddDays(10), "X"));

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                sut.AddFundsAsync(userId: 1, goalId: id, amount: 10m));

            Assert.Contains("not found", ex.Message, StringComparison.OrdinalIgnoreCase);
        }

        [Fact]
        public async Task AddFundsAsync_WhenCompletesGoal_ClampsAndMarksCompleted()
        {
            var repo = new FakeSavingsGoalRepository();
            var subs = new FakeSubscriptionService { IsPremium = true };
            var sut = new SavingsGoalService(repo, subs);

            var id = await repo.CreateAsync(new SavingsGoal(1, 100m, DateTime.Today.AddDays(10), "Trip"));

            await sut.AddFundsAsync(userId: 1, goalId: id, amount: 500m);

            var g = repo.Goals.Single(x => x.ID == id);
            Assert.True(g.IsCompleted);
            Assert.Equal(100m, g.CurrentAmount); 
            Assert.NotNull(g.CompletedAt);
        }

        [Fact]
        public async Task AddFundsAsync_WhenAlreadyCompleted_ThrowsCompleted()
        {
            var repo = new FakeSavingsGoalRepository();
            var subs = new FakeSubscriptionService { IsPremium = true };
            var sut = new SavingsGoalService(repo, subs);

            var id = await repo.CreateAsync(new SavingsGoal(1, 100m, DateTime.Today.AddDays(10), "Trip"));

            await sut.AddFundsAsync(userId: 1, goalId: id, amount: 100m);

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                sut.AddFundsAsync(userId: 1, goalId: id, amount: 10m));

            Assert.Contains("completed", ex.Message, StringComparison.OrdinalIgnoreCase);
        }
    }
}
