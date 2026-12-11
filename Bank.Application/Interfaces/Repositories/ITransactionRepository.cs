using Bank.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Bank.Application.Interfaces.Repositories
{
    public interface ITransactionRepository
    {
        Task<Transaction?> GetByIdAsync(long transactionId);

        Task<IReadOnlyList<Transaction>> GetByAccountIdAsync(
            int accountId);

        Task<IReadOnlyList<Transaction>> GetRecentAsync(int count);

        Task<int> CountAsync();

        Task AddAsync(Transaction transaction);
    }
}