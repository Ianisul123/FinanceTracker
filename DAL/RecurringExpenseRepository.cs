using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Data.SqlClient;
using Model;

namespace DAL
{
    public sealed class RecurringExpenseRepository : IRecurringExpenseRepository
    {
        private readonly string _connectionString;

        public RecurringExpenseRepository(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        public async Task<int> CreateAsync(RecurringExpense r, CancellationToken ct = default)
        {
            const string sql = @"
INSERT INTO RecurringExpense (UserID, Name, Amount, Frequency, NextDueDate)
VALUES (@UserID, @Name, @Amount, @Frequency, @NextDueDate);
SELECT CAST(SCOPE_IDENTITY() AS INT);";

            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync(ct);

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@UserID", r.UserID);
            cmd.Parameters.AddWithValue("@Name", r.Name);
            cmd.Parameters.AddWithValue("@Amount", r.Amount);
            cmd.Parameters.AddWithValue("@Frequency", r.Frequency);

            if (r.NextDueDate is null)
                cmd.Parameters.AddWithValue("@NextDueDate", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@NextDueDate", r.NextDueDate.Value);

            var idObj = await cmd.ExecuteScalarAsync(ct);
            return idObj is null ? 0 : Convert.ToInt32(idObj);
        }

        public async Task<bool> UpdateAsync(RecurringExpense r, CancellationToken ct = default)
        {
            const string sql = @"
UPDATE RecurringExpense
SET Name = @Name,
    Amount = @Amount,
    Frequency = @Frequency,
    NextDueDate = @NextDueDate
WHERE ID = @ID AND UserID = @UserID;";

            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync(ct);

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ID", r.ID);
            cmd.Parameters.AddWithValue("@UserID", r.UserID);
            cmd.Parameters.AddWithValue("@Name", r.Name);
            cmd.Parameters.AddWithValue("@Amount", r.Amount);
            cmd.Parameters.AddWithValue("@Frequency", r.Frequency);

            if (r.NextDueDate is null)
                cmd.Parameters.AddWithValue("@NextDueDate", DBNull.Value);
            else
                cmd.Parameters.AddWithValue("@NextDueDate", r.NextDueDate.Value);

            var rows = await cmd.ExecuteNonQueryAsync(ct);
            return rows == 1;
        }

        public async Task<bool> DeleteAsync(int id, int userId, CancellationToken ct = default)
        {
            const string sql = @"DELETE FROM RecurringExpense WHERE ID = @ID AND UserID = @UserID;";

            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync(ct);

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ID", id);
            cmd.Parameters.AddWithValue("@UserID", userId);

            var rows = await cmd.ExecuteNonQueryAsync(ct);
            return rows == 1;
        }

        public async Task<RecurringExpense?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            const string sql = @"
SELECT ID, UserID, Name, Amount, Frequency, NextDueDate
FROM RecurringExpense
WHERE ID = @ID;";

            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync(ct);

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ID", id);

            using var reader = await cmd.ExecuteReaderAsync(ct);
            if (!await reader.ReadAsync(ct)) return null;

            var rec = new RecurringExpense(
                userId: reader.GetInt32(1),
                name: reader.GetString(2),
                amount: reader.GetDecimal(3),
                frequency: reader.GetString(4),
                nextDueDate: reader.IsDBNull(5) ? null : reader.GetDateTime(5));

            rec.ID = reader.GetInt32(0);
            return rec;
        }

        public async Task<List<RecurringExpense>> GetByUserAsync(int userId, CancellationToken ct = default)
        {
            const string sql = @"
SELECT ID, UserID, Name, Amount, Frequency, NextDueDate
FROM RecurringExpense
WHERE UserID = @UserID
ORDER BY ID DESC;";

            var list = new List<RecurringExpense>();

            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync(ct);

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@UserID", userId);

            using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                var rec = new RecurringExpense(
                    userId: reader.GetInt32(1),
                    name: reader.GetString(2),
                    amount: reader.GetDecimal(3),
                    frequency: reader.GetString(4),
                    nextDueDate: reader.IsDBNull(5) ? null : reader.GetDateTime(5));

                rec.ID = reader.GetInt32(0);
                list.Add(rec);
            }

            return list;
        }

        public async Task<List<RecurringExpense>> GetDueAsync(int userId, DateTime today, CancellationToken ct = default)
        {
            const string sql = @"
SELECT ID, UserID, Name, Amount, Frequency, NextDueDate
FROM RecurringExpense
WHERE UserID = @UserID
  AND NextDueDate IS NOT NULL
  AND NextDueDate <= @Today;";

            var list = new List<RecurringExpense>();

            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync(ct);

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@UserID", userId);
            cmd.Parameters.AddWithValue("@Today", today.Date);

            using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                var rec = new RecurringExpense(
                    userId: reader.GetInt32(1),
                    name: reader.GetString(2),
                    amount: reader.GetDecimal(3),
                    frequency: reader.GetString(4),
                    nextDueDate: reader.IsDBNull(5) ? null : reader.GetDateTime(5));

                rec.ID = reader.GetInt32(0);
                list.Add(rec);
            }

            return list;
        }

        public async Task<bool> UpdateNextDueDateAsync(int id, int userId, DateTime nextDueDate, CancellationToken ct = default)
        {
            const string sql = @"
UPDATE RecurringExpense
SET NextDueDate = @NextDueDate
WHERE ID = @ID AND UserID = @UserID;";

            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync(ct);

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@ID", id);
            cmd.Parameters.AddWithValue("@UserID", userId);
            cmd.Parameters.AddWithValue("@NextDueDate", nextDueDate.Date);

            var rows = await cmd.ExecuteNonQueryAsync(ct);
            return rows == 1;
        }
    }
}
