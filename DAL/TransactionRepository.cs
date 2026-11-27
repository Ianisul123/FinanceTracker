using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Threading;
using System.Threading.Tasks;
using Model;

namespace DAL
{
    public sealed class TransactionRepository : ITransactionRepository
    {
        private readonly string _connectionString;

        public TransactionRepository(string connectionString)
        {
            _connectionString = connectionString
                ?? throw new ArgumentNullException(nameof(connectionString));
        }

        public async Task AddAsync(Transaction t, CancellationToken ct = default)
        {
            const string sql = @"
INSERT INTO [Transaction] (UserId, Name, Amount, Category, [Date], [Type])
VALUES (@UserId, @Name, @Amount, @Category, @Date, @Type);";

            await using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync(ct);

            await using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@UserId", t.UserId);
            cmd.Parameters.AddWithValue("@Name", t.Name);
            cmd.Parameters.AddWithValue("@Amount", t.Amount);
            cmd.Parameters.AddWithValue("@Category", t.Category);
            cmd.Parameters.AddWithValue("@Date", t.Date.Date);
            cmd.Parameters.AddWithValue("@Type", t.Type);

            await cmd.ExecuteNonQueryAsync(ct);
        }

        public async Task UpdateAsync(Transaction t, CancellationToken ct = default)
        {
            const string sql = @"
UPDATE [Transaction]
SET Name = @Name,
    Amount = @Amount,
    Category = @Category,
    [Date] = @Date,
    [Type] = @Type
WHERE Id = @Id AND UserId = @UserId;";

            await using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync(ct);

            await using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@Id", t.Id);
            cmd.Parameters.AddWithValue("@UserId", t.UserId);
            cmd.Parameters.AddWithValue("@Name", t.Name);
            cmd.Parameters.AddWithValue("@Amount", t.Amount);
            cmd.Parameters.AddWithValue("@Category", t.Category);
            cmd.Parameters.AddWithValue("@Date", t.Date.Date);
            cmd.Parameters.AddWithValue("@Type", t.Type);

            await cmd.ExecuteNonQueryAsync(ct);
        }

        public async Task DeleteAsync(int id, int userId, CancellationToken ct = default)
{
    const string sql = @"
DELETE FROM [Transaction]
WHERE Id = @Id AND UserId = @UserId;";

    await using var conn = new SqlConnection(_connectionString);
    await conn.OpenAsync(ct);

    await using var cmd = new SqlCommand(sql, conn);
    cmd.Parameters.AddWithValue("@Id", id);
    cmd.Parameters.AddWithValue("@UserId", userId);

    await cmd.ExecuteNonQueryAsync(ct);
}

        public async Task<Transaction?> GetByIdAsync(int id, int userId, CancellationToken ct = default)
{
    const string sql = @"
SELECT Id, UserId, Name, Amount, Category, [Date], [Type]
FROM [Transaction]
WHERE Id = @Id AND UserId = @UserId;";

    await using var conn = new SqlConnection(_connectionString);
    await conn.OpenAsync(ct);

    await using var cmd = new SqlCommand(sql, conn);
    cmd.Parameters.AddWithValue("@Id", id);
    cmd.Parameters.AddWithValue("@UserId", userId);

    await using var reader = await cmd.ExecuteReaderAsync(ct);

    if (!await reader.ReadAsync(ct))
        return null;

    var t = new Transaction(
        reader.GetInt32(1),
        reader.GetString(2),
        reader.GetDecimal(3),
        reader.GetString(4),
        reader.GetDateTime(5),
        reader.GetString(6));

    t.Id = reader.GetInt32(0);
    return t;
}
        public async Task<List<Transaction>> GetByUserAsync(int userId, CancellationToken ct = default)
        {
            const string sql = @"
SELECT Id, UserId, Name, Amount, Category, [Date], [Type]
FROM [Transaction]
WHERE UserId = @UserId
ORDER BY [Date] DESC, Id DESC;";

            var list = new List<Transaction>();

            await using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync(ct);

            await using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@UserId", userId);

            await using var reader = await cmd.ExecuteReaderAsync(ct);

            while (await reader.ReadAsync(ct))
            {
                var t = new Transaction(
                    reader.GetInt32(1),
                    reader.GetString(2),
                    reader.GetDecimal(3),
                    reader.GetString(4),
                    reader.GetDateTime(5),
                    reader.GetString(6));

                t.Id = reader.GetInt32(0);
                list.Add(t);
            }

            return list;
        }

        public async Task<bool> ExistsAsync(int userId, string name, decimal amount, string category, DateTime date, string type, CancellationToken ct = default) //folosit ca sa nu dubleze tranzactiile generate
        {
            const string sql = @"
SELECT COUNT(1)
FROM [Transaction]
WHERE UserId = @UserId
  AND Name = @Name
  AND Amount = @Amount
  AND Category = @Category
  AND [Type] = @Type
  AND [Date] = @Date;";

            await using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync(ct);

            await using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@UserId", userId);
            cmd.Parameters.AddWithValue("@Name", name);
            cmd.Parameters.AddWithValue("@Amount", amount);
            cmd.Parameters.AddWithValue("@Category", category);
            cmd.Parameters.AddWithValue("@Type", type);
            cmd.Parameters.AddWithValue("@Date", date.Date);

            var result = (int)(await cmd.ExecuteScalarAsync(ct) ?? 0);
            return result > 0;
        }
    }
}
