using Bank.Domain.Entities;
using Bank.Domain.Enums;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Bank.Application.Interfaces.Repositories
{
    public interface IAccountRepository
    {
        Task<Account?> GetByIdAsync(int accountId);

        Task<Account?> GetByNumberAsync(string accountNumber);

        Task<Account?> GetByClientIdAsync(int clientId);

        Task<IReadOnlyList<Account>> GetAllAsync();

        Task<int> CountByStatusAsync(AccountStatus status);

        Task AddAsync(Account account);

        void Update(Account account);
    }
}