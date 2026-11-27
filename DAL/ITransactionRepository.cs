using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Model;

namespace DAL
{
    public interface ITransactionRepository
    {
        Task AddAsync(Transaction t, CancellationToken ct = default);
        Task UpdateAsync(Transaction t, CancellationToken ct = default);
Task DeleteAsync(int id, int userId, CancellationToken ct = default);
Task<Transaction?> GetByIdAsync(int id, int userId, CancellationToken ct = default);
        Task<List<Transaction>> GetByUserAsync(int userId, CancellationToken ct = default);
        Task<bool> ExistsAsync(int userId, string name, decimal amount, string category, DateTime date, string type, CancellationToken ct = default);

    }
}
