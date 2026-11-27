using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using FinanceTracker.Domain.Models;
using Microsoft.Data.SqlClient;
using Model;

namespace DAL
{
    public sealed class SavingsGoalRepository : ISavingsGoalRepository
    {
        private readonly string _connectionString;

        public SavingsGoalRepository(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        public async Task<int> CreateAsync(SavingsGoal goal, CancellationToken ct = default)
        {
            const string sql = @"
INSERT INTO SavingsGoal (UserId, Name, TargetAmount, CurrentAmount, Deadline, IsCompleted, CompletedAt)
VALUES (@UserId, @Name, @TargetAmount, @CurrentAmount, @Deadline, 0, NULL);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

            await using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync(ct);

            await using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@UserId", goal.UserID);
            cmd.Parameters.AddWithValue("@Name", goal.Name);
            cmd.Parameters.AddWithValue("@TargetAmount", goal.TargetAmount);
            cmd.Parameters.AddWithValue("@CurrentAmount", goal.CurrentAmount);
            cmd.Parameters.AddWithValue("@Deadline", goal.Deadline.Date);

            var idObj = await cmd.ExecuteScalarAsync(ct);
            return idObj is null ? 0 : Convert.ToInt32(idObj);
        }

        public async Task<List<SavingsGoal>> GetByUserAsync(int userId, CancellationToken ct = default)
        {
            const string sql = @"
SELECT ID, UserId, Name, TargetAmount, CurrentAmount, Deadline, IsCompleted, CompletedAt
FROM SavingsGoal
WHERE UserId = @UserId
ORDER BY IsCompleted ASC, Deadline ASC, ID DESC;";

            var list = new List<SavingsGoal>();

            await using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync(ct);

            await using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@UserId", userId);

            await using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                var id = reader.GetInt32(0);
                var uid = reader.GetInt32(1);
                var name = reader.GetString(2);
                var target = reader.GetDecimal(3);
                var current = reader.GetDecimal(4);
                var deadline = reader.GetDateTime(5);

                var isCompleted = reader.GetBoolean(6);
                DateTime? completedAt = reader.IsDBNull(7) ? null : reader.GetDateTime(7);

                var g = new SavingsGoal(uid, target, deadline, name) { ID = id };
                g.LoadFromDb(current, isCompleted, completedAt);

                list.Add(g);
            }

            return list;
        }

        public async Task<SavingsGoal?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            const string sql = @"
SELECT ID, UserId, Name, TargetAmount, CurrentAmount, Deadline, IsCompleted, CompletedAt
FROM SavingsGoal
WHERE ID = @Id;";

            await using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync(ct);

            await using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", id);

            await using var reader = await cmd.ExecuteReaderAsync(ct);
            if (!await reader.ReadAsync(ct)) return null;

            var goalId = reader.GetInt32(0);
            var uid = reader.GetInt32(1);
            var name = reader.GetString(2);
            var target = reader.GetDecimal(3);
            var current = reader.GetDecimal(4);
            var deadline = reader.GetDateTime(5);

            var isCompleted = reader.GetBoolean(6);
            DateTime? completedAt = reader.IsDBNull(7) ? null : reader.GetDateTime(7);

            var g = new SavingsGoal(uid, target, deadline, name) { ID = goalId };
            g.LoadFromDb(current, isCompleted, completedAt);

            return g;
        }

        public async Task<bool> AddFundsAsync(int goalId, int userId, decimal amount, CancellationToken ct = default)
        {
            const string sql = @"
UPDATE SavingsGoal
SET CurrentAmount =
    CASE
        WHEN CurrentAmount + @Amount >= TargetAmount THEN TargetAmount
        ELSE CurrentAmount + @Amount
    END,
    IsCompleted =
    CASE
        WHEN CurrentAmount + @Amount >= TargetAmount THEN 1
        ELSE IsCompleted
    END,
    CompletedAt =
    CASE
        WHEN CurrentAmount + @Amount >= TargetAmount AND IsCompleted = 0 THEN GETUTCDATE()
        ELSE CompletedAt
    END
WHERE ID = @Id
  AND UserId = @UserId
  AND IsCompleted = 0;";

            await using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync(ct);

            await using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Amount", amount);
            cmd.Parameters.AddWithValue("@Id", goalId);
            cmd.Parameters.AddWithValue("@UserId", userId);

            var rows = await cmd.ExecuteNonQueryAsync(ct);
            return rows == 1;
        }
    }
}
