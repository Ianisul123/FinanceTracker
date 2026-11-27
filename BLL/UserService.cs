using System;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using DAL;
using Model;

namespace BLL
{
    public sealed class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        private readonly IPasswordHasher _hasher;

        public UserService(IUserRepository repo, IPasswordHasher hasher)
        {
            _repo = repo;
            _hasher = hasher;
        }

        private static bool IsValidEmail(string email) =>
            Regex.IsMatch(
                email,
                @"^[^@\s]+@[^@\s]+\.[^@\s]+$",
                RegexOptions.IgnoreCase);

        public async Task RegisterUserAsync(string name, string email, string password, CancellationToken ct = default)
        {
            if (string.IsNullOrWhiteSpace(name) || name.Length is < 1 or > 50)
                throw new ArgumentException("Name must be between 1 and 50 characters.", nameof(name));

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required.", nameof(email));

            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password is required.", nameof(password));

            var nameTrim = name.Trim();
            var emailNorm = email.Trim().ToLowerInvariant();

            if (!IsValidEmail(emailNorm))
                throw new ArgumentException("Invalid email format.", nameof(email));

            if (await _repo.GetByEmailAsync(emailNorm, ct) is not null)
                throw new InvalidOperationException("Email already registered.");

            var hash = _hasher.Hash(password);

            var user = new User(
                nameTrim,
                emailNorm,
                hash,
                "Free");

            await _repo.AddAsync(user, ct);
        }

        public async Task<(User? User, string? Error)> LoginAsync(string email, string password, CancellationToken ct = default)
        {
          
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return (null, "Email and password are required.");

            var emailNorm = email.Trim().ToLowerInvariant();

            var user = await _repo.GetByEmailAsync(emailNorm, ct);
            if (user is null)
                return (null, "Email not registered. Try signing up.");

            var ok = _hasher.Verify(password, user.PasswordHash);
            if (!ok)
                return (null, "Incorrect password.");

            return (user, null);
        }
    }
}
