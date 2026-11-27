using Model;

namespace DAL
{
    public interface IUserRepository
    {
        Task AddAsync(User user, CancellationToken ct = default);
        Task<User?> GetByEmailAsync(string normalizedEmail, CancellationToken ct = default);
    }
}
