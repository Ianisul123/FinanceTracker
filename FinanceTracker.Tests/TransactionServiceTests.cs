
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using BLL;
using DAL;
using DAL.Filtering;
using FinanceTracker.Tests.Fakes;
using Model;
using Moq;
using Xunit;

namespace FinanceTracker.Tests
{
    public class TransactionServiceTests
    {
        [Fact]
        public async Task AddAsync_CallsRepository_WhenDataIsValid()
        {
            var repo = new Mock<ITransactionRepository>();
            var filterRepo = new Mock<IExpenseFilterRepository>();
            var service = new TransactionService(repo.Object, filterRepo.Object);

            await service.AddAsync(
                userId: 1,
                name: "Groceries",
                amount: 50m,
                category: "Food",
                date: new DateTime(2025, 1, 1),
                type: "Expense");

            repo.Verify(r => r.AddAsync(
                It.Is<Transaction>(t =>
                    t.UserId == 1 &&
                    t.Name == "Groceries" &&
                    t.Amount == 50m &&
                    t.Category == "Food" &&
                    t.Date == new DateTime(2025, 1, 1) &&
                    t.Type == "Expense"),
                It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task AddAsync_Throws_WhenNameIsInvalid()
        {
            var repo = new Mock<ITransactionRepository>();
            var filterRepo = new Mock<IExpenseFilterRepository>();
            var service = new TransactionService(repo.Object, filterRepo.Object);

            await Assert.ThrowsAsync<ArgumentException>(() =>
                service.AddAsync(
                    userId: 1,
                    name: " ",
                    amount: 10m,
                    category: "Food",
                    date: DateTime.Today,
                    type: "Expense"));

            repo.Verify(r => r.AddAsync(
                It.IsAny<Transaction>(),
                It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task AddAsync_Throws_WhenAmountIsNotPositive()
        {
            var repo = new Mock<ITransactionRepository>();
            var filterRepo = new Mock<IExpenseFilterRepository>();
            var service = new TransactionService(repo.Object, filterRepo.Object);

            await Assert.ThrowsAsync<ArgumentException>(() =>
                service.AddAsync(
                    userId: 1,
                    name: "Groceries",
                    amount: 0m,
                    category: "Food",
                    date: DateTime.Today,
                    type: "Expense"));

            repo.Verify(r => r.AddAsync(
                It.IsAny<Transaction>(),
                It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task AddAsync_Throws_WhenTypeIsInvalid()
        {
            var repo = new Mock<ITransactionRepository>();
            var filterRepo = new Mock<IExpenseFilterRepository>();
            var service = new TransactionService(repo.Object, filterRepo.Object);

            await Assert.ThrowsAsync<ArgumentException>(() =>
                service.AddAsync(
                    userId: 1,
                    name: "Groceries",
                    amount: 10m,
                    category: "Food",
                    date: DateTime.Today,
                    type: "Other"));

            repo.Verify(r => r.AddAsync(
                It.IsAny<Transaction>(),
                It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task UpdateAsync_UpdatesTransaction_WhenDataIsValid_AndUserOwnsIt()
        {
            var repo = new Mock<ITransactionRepository>();
            var filterRepo = new Mock<IExpenseFilterRepository>();
            var service = new TransactionService(repo.Object, filterRepo.Object);

            var existing = new Transaction(
                userId: 1,
                name: "OldName",
                amount: 10m,
                category: "OldCat",
                date: new DateTime(2025, 1, 1),
                type: "Expense")
            {
                Id = 5
            };

            repo.Setup(r => r.GetByIdAsync(
                5, 1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existing);

            await service.UpdateAsync(
                id: 5,
                userId: 1,
                name: "NewName",
                amount: 20m,
                category: "NewCat",
                date: new DateTime(2025, 2, 2),
                type: "Income");

            repo.Verify(r => r.UpdateAsync(
                It.Is<Transaction>(t =>
                    t.Id == 5 &&
                    t.UserId == 1 &&
                    t.Name == "NewName" &&
                    t.Amount == 20m &&
                    t.Category == "NewCat" &&
                    t.Date == new DateTime(2025, 2, 2) &&
                    t.Type == "Income"),
                It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task UpdateAsync_Throws_WhenTransactionNotFound()
        {
            var repo = new Mock<ITransactionRepository>();
            var filterRepo = new Mock<IExpenseFilterRepository>();
            var service = new TransactionService(repo.Object, filterRepo.Object);

            repo.Setup(r => r.GetByIdAsync(
                5, 1, It.IsAny<CancellationToken>()))
                .ReturnsAsync((Transaction?)null);

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.UpdateAsync(
                    id: 5,
                    userId: 1,
                    name: "NewName",
                    amount: 20m,
                    category: "NewCat",
                    date: DateTime.Today,
                    type: "Expense"));

            Assert.Equal("Transaction not found.", ex.Message);

            repo.Verify(r => r.UpdateAsync(
                It.IsAny<Transaction>(),
                It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task UpdateAsync_Throws_WhenUserDoesNotOwnTransaction()
        {
            var repo = new Mock<ITransactionRepository>();
            var filterRepo = new Mock<IExpenseFilterRepository>();
            var service = new TransactionService(repo.Object, filterRepo.Object);

            var existing = new Transaction(
                userId: 99,
                name: "OldName",
                amount: 10m,
                category: "OldCat",
                date: DateTime.Today,
                type: "Expense")
            {
                Id = 5
            };

            repo.Setup(r => r.GetByIdAsync(
                5, 1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existing);

            var ex = await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.UpdateAsync(
                    id: 5,
                    userId: 1,
                    name: "NewName",
                    amount: 20m,
                    category: "NewCat",
                    date: DateTime.Today,
                    type: "Expense"));

            Assert.Equal("You cannot edit this transaction.", ex.Message);

            repo.Verify(r => r.UpdateAsync(
                It.IsAny<Transaction>(),
                It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task DeleteAsync_CallsRepositoryDelete_WhenUserOwnsTransaction()
        {
            var repo = new Mock<ITransactionRepository>();
            var filterRepo = new Mock<IExpenseFilterRepository>();
            var service = new TransactionService(repo.Object, filterRepo.Object);

            var existing = new Transaction(
                1, "Groceries", 50m, "Food",
                DateTime.Today, "Expense")
            {
                Id = 10
            };

            repo.Setup(r => r.GetByIdAsync(
                10, 1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existing);

            await service.DeleteAsync(10, 1);

            repo.Verify(r => r.DeleteAsync(
                10, 1, It.IsAny<CancellationToken>()),
                Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_Throws_WhenUserDoesNotOwnTransaction()
        {
            var repo = new Mock<ITransactionRepository>();
            var filterRepo = new Mock<IExpenseFilterRepository>();
            var service = new TransactionService(repo.Object, filterRepo.Object);

            var existing = new Transaction(
                99, "Rent", 500m, "Housing",
                DateTime.Today, "Expense")
            {
                Id = 10
            };

            repo.Setup(r => r.GetByIdAsync(
                10, 1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existing);

            await Assert.ThrowsAsync<InvalidOperationException>(
                () => service.DeleteAsync(10, 1));

            repo.Verify(r => r.DeleteAsync(
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<CancellationToken>()),
                Times.Never);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsNull_WhenUserDoesNotOwnTransaction()
        {
            var repo = new Mock<ITransactionRepository>();
            var filterRepo = new Mock<IExpenseFilterRepository>();
            var service = new TransactionService(repo.Object, filterRepo.Object);

            var existing = new Transaction(
                99, "Rent", 500m, "Housing",
                DateTime.Today, "Expense")
            {
                Id = 10
            };

            repo.Setup(r => r.GetByIdAsync(
                10, 1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existing);

            var result = await service.GetByIdAsync(10, 1);

            Assert.Null(result);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsTransaction_WhenUserOwnsIt()
        {
            var repo = new Mock<ITransactionRepository>();
            var filterRepo = new Mock<IExpenseFilterRepository>();
            var service = new TransactionService(repo.Object, filterRepo.Object);

            var existing = new Transaction(
                1, "Groceries", 50m, "Food",
                DateTime.Today, "Expense")
            {
                Id = 10
            };

            repo.Setup(r => r.GetByIdAsync(
                10, 1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(existing);

            var result = await service.GetByIdAsync(10, 1);

            Assert.Same(existing, result);
        }

        [Fact]
        public async Task GetForUserAsync_ReturnsTransactionsFromRepository()
        {
            var repo = new Mock<ITransactionRepository>();
            var filterRepo = new Mock<IExpenseFilterRepository>();
            var service = new TransactionService(repo.Object, filterRepo.Object);

            var list = new List<Transaction>
            {
                new Transaction(
                    1, "T1", 10m, "Food",
                    DateTime.Today, "Expense"),

                new Transaction(
                    1, "T2", 20m, "Food",
                    DateTime.Today, "Income")
            };

            repo.Setup(r => r.GetByUserAsync(
                1, It.IsAny<CancellationToken>()))
                .ReturnsAsync(list);

            var result = await service.GetForUserAsync(
                1, CancellationToken.None);

            Assert.Equal(2, result.Count);
            Assert.Same(list, result);
        }

        [Fact]
        public async Task GetFilteredExpensesAsync_WhenFromAfterTo_ThrowsArgumentException()
        {
            var repo = new Mock<ITransactionRepository>();
            var fakeFilterRepo = new FakeExpenseFilterRepository();
            var service = new TransactionService(repo.Object, fakeFilterRepo);

            var filter = new ExpenseFilter
            {
                From = new DateTime(2026, 1, 10),
                To = new DateTime(2026, 1, 1)
            };

            await Assert.ThrowsAsync<ArgumentException>(() =>
                service.GetFilteredExpensesAsync(
                    userId: 1,
                    filter: filter));
        }

        [Fact]
        public async Task GetFilteredExpensesAsync_ReturnsTransactionsTotalsAndCategories()
        {
            var repo = new Mock<ITransactionRepository>();

            var fakeFilterRepo = new FakeExpenseFilterRepository
            {
                FilteredToReturn = new List<Transaction>
                {
                    new Transaction(
                        1, "Groceries", 30.00m, "Food",
                        new DateTime(2026, 1, 14), "Expense")
                    {
                        Id = 10
                    },

                    new Transaction(
                        1, "Netflix", 12.00m, "Entertainment",
                        new DateTime(2026, 1, 5), "Expense")
                    {
                        Id = 11
                    }
                },

                TotalsToReturn = new List<CategoryTotalRow>
                {
                    new CategoryTotalRow
                    {
                        Category = "Food",
                        Total = 30.00m
                    },

                    new CategoryTotalRow
                    {
                        Category = "Entertainment",
                        Total = 12.00m
                    }
                },

                CategoriesToReturn = new List<string>
                {
                    "Food",
                    "Entertainment",
                    "Transport"
                }
            };

            var service = new TransactionService(
                repo.Object, fakeFilterRepo);

            var filter = new ExpenseFilter
            {
                Category = "All",
                Type = "Expense",
                From = new DateTime(2026, 1, 1),
                To = new DateTime(2026, 1, 31)
            };

            var result = await service.GetFilteredExpensesAsync(
                userId: 1,
                filter: filter);

            Assert.NotNull(result);
            Assert.Equal(2, result.Transactions.Count);
            Assert.Equal(2, result.TotalsPerCategory.Count);
            Assert.Equal(3, result.AvailableCategories.Count);
        }

        [Fact]
        public async Task GetFilteredExpensesAsync_PassesUserIdAndFilterToRepository()
        {
            var repo = new Mock<ITransactionRepository>();
            var fakeFilterRepo = new FakeExpenseFilterRepository();
            var service = new TransactionService(repo.Object, fakeFilterRepo);

            var filter = new ExpenseFilter
            {
                Category = "Entertainment",
                Type = "Expense",
                From = new DateTime(2026, 1, 1),
                To = new DateTime(2026, 1, 15)
            };

            await service.GetFilteredExpensesAsync(
                userId: 99,
                filter: filter);

            Assert.Equal(99, fakeFilterRepo.LastUserId);
            Assert.NotNull(fakeFilterRepo.LastFilter);

            Assert.Equal(
                "Entertainment",
                fakeFilterRepo.LastFilter!.Category);

            Assert.Equal(
                "Expense",
                fakeFilterRepo.LastFilter.Type);

            Assert.Equal(
                new DateTime(2026, 1, 1),
                fakeFilterRepo.LastFilter.From);

            Assert.Equal(
                new DateTime(2026, 1, 15),
                fakeFilterRepo.LastFilter.To);

            Assert.True(fakeFilterRepo.FilterCalls >= 1);
            Assert.True(fakeFilterRepo.TotalsCalls >= 1);
            Assert.True(fakeFilterRepo.CategoriesCalls >= 1);
        }

        [Fact]
        public async Task GetFilteredExpensesAsync_WhenNoResults_ReturnsEmptyLists()
        {
            var repo = new Mock<ITransactionRepository>();

            var fakeFilterRepo = new FakeExpenseFilterRepository
            {
                FilteredToReturn = new List<Transaction>(),
                TotalsToReturn = new List<CategoryTotalRow>(),
                CategoriesToReturn = new List<string>()
            };

            var service = new TransactionService(
                repo.Object, fakeFilterRepo);

            var filter = new ExpenseFilter
            {
                Category = "Food",
                Type = "Expense"
            };

            var result = await service.GetFilteredExpensesAsync(
                userId: 1,
                filter: filter);

            Assert.NotNull(result);
            Assert.Empty(result.Transactions);
            Assert.Empty(result.TotalsPerCategory);
            Assert.Empty(result.AvailableCategories);
        }
    }
}
