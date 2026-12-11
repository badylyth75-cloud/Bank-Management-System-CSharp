using Bank.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Bank.Application.Interfaces.Repositories
{
    public interface IUserRepository
    {
        Task<User?> GetByIdAsync(int userId);

        Task<User?> GetByUserNameAsync(string userName);

        Task<IReadOnlyList<User>> GetAllAsync();

        Task<int> CountActiveAsync();

        Task AddAsync(User user);

        void Update(User user);
    }

}