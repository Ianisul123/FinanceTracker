using System;
using System.Threading;
using System.Threading.Tasks;
using BLL;
using DAL;
using Model;
using Moq;
using Xunit;

namespace FinanceTracker.Tests
{
    public class UserServiceTests
    {

        [Fact]
        public async Task RegisterUserAsync_CreatesUser_WhenDataIsValid() //date valide si email inexistent
        {
            var repo = new Mock<IUserRepository>();
            var hasher = new Mock<IPasswordHasher>();

            repo.Setup(r => r.GetByEmailAsync("test@example.com", It.IsAny<CancellationToken>()))
                .ReturnsAsync((User?)null);

            hasher.Setup(h => h.Hash("Password123")).Returns("HASHED_PASS");

            var service = new UserService(repo.Object, hasher.Object);

            await service.RegisterUserAsync("Ianis", "test@example.com", "Password123");

            repo.Verify(r => r.GetByEmailAsync("test@example.com", It.IsAny<CancellationToken>()), Times.Once);
            repo.Verify(r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Once);
            hasher.Verify(h => h.Hash("Password123"), Times.Once);
        }

        [Fact]
        public async Task RegisterUserAsync_Throws_WhenEmailAlreadyRegistered() // email deja existent
        {
            var repo = new Mock<IUserRepository>();
            var hasher = new Mock<IPasswordHasher>();

            var existing = new User("Other", "test@example.com", "hash", "Free");

            repo.Setup(r => r.GetByEmailAsync("test@example.com", It.IsAny<CancellationToken>()))
                .ReturnsAsync(existing);

            var service = new UserService(repo.Object, hasher.Object);

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                service.RegisterUserAsync("Ianis", "test@example.com", "Password123"));

            repo.Verify(r => r.AddAsync(It.IsAny<User>(), It.IsAny<CancellationToken>()), Times.Never);
        }

        [Fact]
        public async Task RegisterUserAsync_Throws_WhenEmailFormatIsWrong() // email format incorect
        {
            var repo = new Mock<IUserRepository>();
            var hasher = new Mock<IPasswordHasher>();
            var service = new UserService(repo.Object, hasher.Object);

            await Assert.ThrowsAsync<ArgumentException>(() =>
                service.RegisterUserAsync("Ianis", "ianis@gmail", "Password123"));

            repo.Verify(r => r.GetByEmailAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()), Times.Never);
            hasher.Verify(h => h.Hash(It.IsAny<string>()), Times.Never);
        }


        [Fact]
        public async Task LoginAsync_ReturnsUser_WhenCredentialsAreCorrect() // date valide returneaza user ul
        {
            var repo = new Mock<IUserRepository>();
            var hasher = new Mock<IPasswordHasher>();

            var storedUser = new User("Ianis", "ianis@test.com", "HASHED", "Free");

            repo.Setup(r => r.GetByEmailAsync("ianis@test.com", It.IsAny<CancellationToken>()))
                .ReturnsAsync(storedUser);

            hasher.Setup(h => h.Verify("Password123", "HASHED")).Returns(true);

            var service = new UserService(repo.Object, hasher.Object);

            var (user, error) = await service.LoginAsync("  Ianis@Test.com  ", "Password123");

            Assert.NotNull(user);
            Assert.Null(error);
            Assert.Equal("ianis@test.com", user!.Email);
        }

        [Fact]
        public async Task LoginAsync_ReturnsError_WhenEmailNotRegistered() // email inexistent
        {
            var repo = new Mock<IUserRepository>();
            var hasher = new Mock<IPasswordHasher>();

            repo.Setup(r => r.GetByEmailAsync("new@test.com", It.IsAny<CancellationToken>()))
                .ReturnsAsync((User?)null);

            var service = new UserService(repo.Object, hasher.Object);

            var (user, error) = await service.LoginAsync("new@test.com", "Password123");

            Assert.Null(user);
            Assert.Equal("Email not registered. Try signing up.", error);
        }

        [Fact]
        public async Task LoginAsync_ReturnsError_WhenPasswordIsWrong() // parola incorecta
        {
            var repo = new Mock<IUserRepository>();
            var hasher = new Mock<IPasswordHasher>();

            var storedUser = new User("Ianis", "ianis@test.com", "HASHED", "Free");

            repo.Setup(r => r.GetByEmailAsync("ianis@test.com", It.IsAny<CancellationToken>()))
                .ReturnsAsync(storedUser);

            hasher.Setup(h => h.Verify("WrongPass", "HASHED")).Returns(false);

            var service = new UserService(repo.Object, hasher.Object);

            var (user, error) = await service.LoginAsync("ianis@test.com", "WrongPass");

            Assert.Null(user);
            Assert.Equal("Incorrect password.", error);
        }
    }
}
