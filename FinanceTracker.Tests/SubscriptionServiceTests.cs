using System;
using System.Threading.Tasks;
using BLL;
using BLL.Exceptions;
using FinanceTracker.Domain.Models.Model;
using FinanceTracker.Tests.Fakes;
using Model;
using Xunit;

namespace FinanceTracker.Tests
{
    public sealed class SubscriptionServiceTests
    {
        [Fact]
        public async Task GetPlanAsync_WhenFree_ReturnsFree_AndDoesNotDowngrade()
        {
            var repo = new FakeSubscriptionRepository
            {
                Plan = SubscriptionPlan.Free,
                PremiumUntil = null
            };

            var pay = new FakePaymentService(success: true);
            var sut = new SubscriptionService(repo, pay);

            var plan = await sut.GetPlanAsync(userId: 1);

            Assert.Equal(SubscriptionPlan.Free, plan);
            Assert.Equal(0, repo.SetFreeCalls);
        }

        [Fact]
        public async Task GetPlanAsync_WhenPremiumAndNotExpired_ReturnsPremium_AndDoesNotDowngrade()
        {
            var repo = new FakeSubscriptionRepository
            {
                Plan = SubscriptionPlan.Premium,
                PremiumUntil = DateTime.UtcNow.AddDays(10)
            };

            var pay = new FakePaymentService(success: true);
            var sut = new SubscriptionService(repo, pay);

            var plan = await sut.GetPlanAsync(1);

            Assert.Equal(SubscriptionPlan.Premium, plan);
            Assert.Equal(0, repo.SetFreeCalls);
        }

        [Fact]
        public async Task GetPlanAsync_WhenPremiumAndExpired_DowngradesAndReturnsFree()
        {
            var repo = new FakeSubscriptionRepository
            {
                Plan = SubscriptionPlan.Premium,
                PremiumUntil = DateTime.UtcNow.AddDays(-1)
            };

            var pay = new FakePaymentService(success: true);
            var sut = new SubscriptionService(repo, pay);

            var plan = await sut.GetPlanAsync(1);

            Assert.Equal(SubscriptionPlan.Free, plan);
            Assert.Equal(1, repo.SetFreeCalls);
            Assert.Null(repo.PremiumUntil);
        }

        [Fact]
        public async Task IsPremiumAsync_WhenExpired_ReturnsFalse()
        {
            var repo = new FakeSubscriptionRepository
            {
                Plan = SubscriptionPlan.Premium,
                PremiumUntil = DateTime.UtcNow.AddHours(-2)
            };

            var pay = new FakePaymentService(success: true);
            var sut = new SubscriptionService(repo, pay);

            var isPremium = await sut.IsPremiumAsync(1);

            Assert.False(isPremium);
            Assert.Equal(1, repo.SetFreeCalls); 
        }

        [Fact]
        public async Task UpgradeToPremiumAsync_WhenPaymentSucceeds_SetsPremiumWithUntil()
        {
            var repo = new FakeSubscriptionRepository
            {
                Plan = SubscriptionPlan.Free
            };

            var pay = new FakePaymentService(success: true);
            var sut = new SubscriptionService(repo, pay);

            await sut.UpgradeToPremiumAsync(1);

            Assert.Equal(SubscriptionPlan.Premium, repo.Plan);
            Assert.NotNull(repo.PremiumUntil);
            Assert.True(repo.PremiumUntil > DateTime.UtcNow);
            Assert.Equal(1, repo.SetPremiumCalls);
            Assert.Equal(1, pay.Calls);
        }

        [Fact]
        public async Task UpgradeToPremiumAsync_WhenPaymentFails_ThrowsPaymentFailedException_AndDoesNotSetPremium()
        {
            var repo = new FakeSubscriptionRepository
            {
                Plan = SubscriptionPlan.Free
            };

            var pay = new FakePaymentService(success: false, error: "Card declined");
            var sut = new SubscriptionService(repo, pay);

            var ex = await Assert.ThrowsAsync<PaymentFailedException>(() => sut.UpgradeToPremiumAsync(1));

            Assert.Contains("Card declined", ex.Message);
            Assert.Equal(SubscriptionPlan.Free, repo.Plan);
            Assert.Equal(0, repo.SetPremiumCalls);
            Assert.Equal(1, pay.Calls);
        }
    }
}
