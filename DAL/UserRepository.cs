using FinanceTracker.DAL;
using Microsoft.EntityFrameworkCore;
using Model;

namespace DAL
{
    public class UserRepository : IUserRepository
    {
        private readonly AppDbContext _context;
        public UserRepository(AppDbContext context) => _context = context;

        public async Task AddAsync(User user, CancellationToken ct = default)
        {
            await _context.Users.AddAsync(user, ct);
            await _context.SaveChangesAsync(ct);
        }

        public Task<User?> GetByEmailAsync(string normalizedEmail, CancellationToken ct = default)
        {
            var email = normalizedEmail.Trim().ToLowerInvariant();
            return _context.Users.FirstOrDefaultAsync(u => u.Email == email, ct);
        }
    }
}
