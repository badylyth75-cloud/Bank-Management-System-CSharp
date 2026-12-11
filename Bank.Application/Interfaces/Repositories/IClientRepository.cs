using Bank.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Bank.Application.Interfaces.Repositories
{
    public interface IClientRepository
    {
        Task<Client?> GetByIdAsync(int clientId);

        Task<Client?> GetByPersonIdAsync(int personId);

        Task<IReadOnlyList<Client>> GetAllAsync();

        Task<int> CountActiveAsync();

        Task AddAsync(Client client);

        void Update(Client client);
    }
}