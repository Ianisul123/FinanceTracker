using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;

namespace DAL
{
    public sealed class AdminRepository : IAdminRepository
    {
        private readonly string _cs;
        public AdminRepository(string connectionString) => _cs = connectionString ?? throw new ArgumentNullException(nameof(connectionString));

        public async Task<List<AdminUserRow>> GetAllUsersAsync(CancellationToken ct = default)
        {
            const string sql = @"
SELECT ID, Name, Email, [Plan], PremiumUntil, [Role]
FROM Users
ORDER BY ID;";

            var list = new List<AdminUserRow>();

            await using var conn = new SqlConnection(_cs);
            await conn.OpenAsync(ct);

            await using var cmd = new SqlCommand(sql, conn);
            await using var r = await cmd.ExecuteReaderAsync(ct);

            while (await r.ReadAsync(ct))
            {
                list.Add(new AdminUserRow(
                    r.GetInt32(0),
                    r.GetString(1),
                    r.GetString(2),
                    r.GetString(3),
                    r.IsDBNull(4) ? null : r.GetDateTime(4),
                    r.IsDBNull(5) ? "User" : r.GetString(5)
                ));
            }

            return list;
        }

        public async Task<AdminUserRow?> GetUserByIdAsync(int userId, CancellationToken ct = default)
        {
            const string sql = @"
SELECT ID, Name, Email, [Plan], PremiumUntil, [Role]
FROM Users
WHERE ID = @Id;";

            await using var conn = new SqlConnection(_cs);
            await conn.OpenAsync(ct);

            await using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", userId);

            await using var r = await cmd.ExecuteReaderAsync(ct);
            if (!await r.ReadAsync(ct)) return null;

            return new AdminUserRow(
                r.GetInt32(0),
                r.GetString(1),
                r.GetString(2),
                r.GetString(3),
                r.IsDBNull(4) ? null : r.GetDateTime(4),
                r.IsDBNull(5) ? "User" : r.GetString(5)
            );
        }

        public async Task<string?> GetRoleAsync(int userId, CancellationToken ct = default)
        {
            const string sql = @"SELECT [Role] FROM Users WHERE ID = @Id;";

            await using var conn = new SqlConnection(_cs);
            await conn.OpenAsync(ct);

            await using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", userId);

            var result = await cmd.ExecuteScalarAsync(ct);
            return (result as string)?.Trim();
        }

        public async Task<bool> UpdatePlanAsync(int userId, string plan, DateTime? premiumUntilUtc, CancellationToken ct = default)
        {
            const string sql = @"
UPDATE Users
SET [Plan] = @Plan,
    PremiumUntil = @Until
WHERE ID = @Id;";

            await using var conn = new SqlConnection(_cs);
            await conn.OpenAsync(ct);

            await using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", userId);
            cmd.Parameters.AddWithValue("@Plan", plan);
            cmd.Parameters.AddWithValue("@Until", (object?)premiumUntilUtc ?? DBNull.Value);

            var rows = await cmd.ExecuteNonQueryAsync(ct);
            return rows == 1;
        }

        public async Task<bool> UpdateRoleAsync(int userId, string role, CancellationToken ct = default)
        {
            const string sql = @"UPDATE Users SET [Role] = @Role WHERE ID = @Id;";

            await using var conn = new SqlConnection(_cs);
            await conn.OpenAsync(ct);

            await using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", userId);
            cmd.Parameters.AddWithValue("@Role", role);

            var rows = await cmd.ExecuteNonQueryAsync(ct);
            return rows == 1;
        }
    }
}
