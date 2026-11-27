using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using DAL.Filtering;
using Microsoft.Data.SqlClient;
using Model;

namespace DAL
{
    public sealed class ExpenseFilterRepository : IExpenseFilterRepository
    {
        private readonly string _connectionString;

        public ExpenseFilterRepository(string connectionString)
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        public async Task<List<Transaction>> GetFilteredAsync(int userId, ExpenseFilter filter, CancellationToken ct = default)
        {
            var (whereSql, parameters) = BuildWhere(userId, filter);

            var sql = $@"
                SELECT Id, UserId, Name, Amount, Category, [Date], [Type]
                FROM [Transaction]
                {whereSql}
                ORDER BY [Date] DESC, Id DESC;";

            var list = new List<Transaction>();

            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync(ct);

            using var cmd = new SqlCommand(sql, conn);
            foreach (var p in parameters) cmd.Parameters.Add(p);

            using var reader = await cmd.ExecuteReaderAsync(ct);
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

        public async Task<List<CategoryTotalRow>> GetTotalsPerCategoryAsync(int userId, ExpenseFilter filter, CancellationToken ct = default)
        {
            var (whereSql, parameters) = BuildWhere(userId, filter);

            var sql = $@"
                SELECT Category, SUM(Amount) AS Total
                FROM [Transaction]
                {whereSql}
                GROUP BY Category
                ORDER BY Category;";

            var totals = new List<CategoryTotalRow>();

            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync(ct);

            using var cmd = new SqlCommand(sql, conn);
            foreach (var p in parameters) cmd.Parameters.Add(p);

            using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
            {
                totals.Add(new CategoryTotalRow
                {
                    Category = reader.GetString(0),
                    Total = reader.GetDecimal(1)
                });
            }

            return totals;
        }

        public async Task<List<string>> GetDistinctCategoriesAsync(int userId, CancellationToken ct = default)
        {
            const string sql = @"
                SELECT DISTINCT Category
                FROM [Transaction]
                WHERE UserId = @UserId
                ORDER BY Category;";

            var result = new List<string>();

            using var conn = new SqlConnection(_connectionString);
            await conn.OpenAsync(ct);

            using var cmd = new SqlCommand(sql, conn);
            cmd.Parameters.AddWithValue("@UserId", userId);

            using var reader = await cmd.ExecuteReaderAsync(ct);
            while (await reader.ReadAsync(ct))
                result.Add(reader.GetString(0));

            return result;
        }

        private static (string whereSql, List<SqlParameter> parameters) BuildWhere(int userId, ExpenseFilter filter)
        {
            var sb = new StringBuilder("WHERE UserId = @UserId");
            var parameters = new List<SqlParameter>
            {
                new SqlParameter("@UserId", userId)
            };

            if (!string.IsNullOrWhiteSpace(filter.Type) && filter.Type != "All")
            {
                sb.Append(" AND [Type] = @Type");
                parameters.Add(new SqlParameter("@Type", filter.Type.Trim()));
            }

            if (!string.IsNullOrWhiteSpace(filter.Category) && filter.Category != "All")
            {
                sb.Append(" AND Category = @Category");
                parameters.Add(new SqlParameter("@Category", filter.Category.Trim()));
            }

            if (filter.From.HasValue)
            {
                sb.Append(" AND [Date] >= @From");
                parameters.Add(new SqlParameter("@From", filter.From.Value.Date));
            }

            if (filter.To.HasValue)
            {
                sb.Append(" AND [Date] <= @To");
                parameters.Add(new SqlParameter("@To", filter.To.Value.Date));
            }

            return (sb.ToString(), parameters);
        }
    }
}
