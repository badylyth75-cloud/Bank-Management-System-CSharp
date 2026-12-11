using Bank.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Bank.Application.Interfaces.Repositories
{
    public interface ICurrencyRepository
    {
        Task<Currency?> GetByIdAsync(int currencyId);

        Task<Currency?> GetByCodeAsync(string currencyCode);

        Task<IReadOnlyList<Currency>> GetAllAsync();

        Task<IReadOnlyList<Currency>> GetAllActiveAsync();

        Task AddAsync(Currency currency);

        void Update(Currency currency);
    }
}