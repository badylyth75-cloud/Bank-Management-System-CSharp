using Bank.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Bank.Application.Interfaces.Repositories
{
    public interface IClientRepository
    {
        Task<Client?> GetByIdAsync(int clientId);

        Task<IReadOnlyList<Client>> GetAllAsync();

        Task<int> CountActiveAsync();

        Task<int> AddAsync(Client client);

        void Update(Client client);
    }
}