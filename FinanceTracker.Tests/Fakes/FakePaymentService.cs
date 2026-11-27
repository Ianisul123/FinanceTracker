using System.Threading;
using System.Threading.Tasks;
using BLL;

namespace FinanceTracker.Tests.Fakes
{
    public sealed class FakePaymentService : IPaymentService
    {
        private readonly bool _success;
        private readonly string? _error;

        public int Calls { get; private set; }

        public FakePaymentService(bool success, string? error = null)
        {
            _success = success;
            _error = error;
        }

        public Task<(bool Success, string? Error)> ProcessUpgradePaymentAsync(int userId, CancellationToken ct = default)
        {
            Calls++;
            return Task.FromResult((_success, _success ? null : _error ?? "Payment failed."));
        }
    }
}
