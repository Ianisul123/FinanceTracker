using System.Threading;
using System.Threading.Tasks;

namespace BLL
{
    public interface IPaymentService
    {
        Task<(bool Success, string? Error)> ProcessUpgradePaymentAsync(int userId, CancellationToken ct = default);
    }
}
