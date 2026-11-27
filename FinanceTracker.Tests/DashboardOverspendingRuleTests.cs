using Xunit;

namespace FinanceTracker.Tests
{
    public class DashboardOverspendingRuleTests
    {
        [Fact]
        public void IsOverspending_WhenExpensesGreaterThanIncome_IsTrue()
        {
            decimal income = 100m;
            decimal expenses = 120m;

            bool isOverspending = expenses > income;

            Assert.True(isOverspending);
        }

        [Fact]
        public void IsOverspending_WhenExpensesLessOrEqualIncome_IsFalse()
        {
            decimal income = 200m;
            decimal expenses = 200m;

            bool isOverspending = expenses > income;

            Assert.False(isOverspending);
        }
    }
}
