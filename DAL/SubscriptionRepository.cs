using System;
using System.Threading;
using System.Threading.Tasks;
using FinanceTracker.Domain.Models.Model;
using Microsoft.Data.SqlClient;
using Model;

namespace DAL
{
    public sealed class SubscriptionRepository : ISubscriptionRepository
    {
        private readonly string _connectionString;

        public SubscriptionRepository(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        public async Task<SubscriptionPlan> GetPlanAsync(int userId, CancellationToken ct = default)
        {
            const string sql = @"SELECT [Plan] FROM Users WHERE ID = @UserId;";

            await using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync(ct);

            await using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@UserId", userId);

            var result = await cmd.ExecuteScalarAsync(ct);
            var planText = (result as string)?.Trim();

            return string.Equals(planText, "Premium", StringComparison.OrdinalIgnoreCase)
                ? SubscriptionPlan.Premium
                : SubscriptionPlan.Free;
        }

        public async Task<DateTime?> GetPremiumUntilAsync(int userId, CancellationToken ct = default)
        {
            const string sql = @"SELECT PremiumUntil FROM Users WHERE ID = @UserId;";

            await using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync(ct);

            await using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@UserId", userId);

            var result = await cmd.ExecuteScalarAsync(ct);
            if (result == null || result == DBNull.Value) return null;

            return (DateTime)result;
        }

        public async Task SetPremiumAsync(int userId, DateTime premiumUntilUtc, CancellationToken ct = default)
        {
            const string sql = @"UPDATE Users SET [Plan] = 'Premium', PremiumUntil = @Until WHERE ID = @UserId;";

            await using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync(ct);

            await using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@UserId", userId);
            cmd.Parameters.AddWithValue("@Until", premiumUntilUtc);

            await cmd.ExecuteNonQueryAsync(ct);
        }

        public async Task SetFreeAsync(int userId, CancellationToken ct = default)
        {
            const string sql = @"UPDATE Users SET [Plan] = 'Free', PremiumUntil = NULL WHERE ID = @UserId;";

            await using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync(ct);

            await using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@UserId", userId);

            await cmd.ExecuteNonQueryAsync(ct);
        }

    }
}
