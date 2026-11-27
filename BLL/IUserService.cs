using System.Threading;
using System.Threading.Tasks;
using Model;

namespace BLL
{
    public interface IUserService
    {
        Task RegisterUserAsync(string name, string email, string password, CancellationToken ct = default);
        Task<(User? User, string? Error)> LoginAsync(string email, string password, CancellationToken ct = default);
    }
}
