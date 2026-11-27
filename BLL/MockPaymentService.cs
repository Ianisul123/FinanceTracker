using System;
using System.Threading;
using System.Threading.Tasks;

namespace BLL
{
    public sealed class MockPaymentService : IPaymentService
    {
       private const bool AlwaysSucceed = true;

        public Task<(bool Success, string? Error)> ProcessUpgradePaymentAsync(int userId, CancellationToken ct = default)
        {
            if (AlwaysSucceed)
                return Task.FromResult((true, (string?)null));

            var ok = Random.Shared.Next(1, 6) != 1;
            return Task.FromResult(ok
                ? (true, (string?)null)
                : (false, "Payment failed. Please try again."));
        }
    }
}
