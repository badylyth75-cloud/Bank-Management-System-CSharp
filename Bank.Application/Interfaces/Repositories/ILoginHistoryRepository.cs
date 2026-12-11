using Bank.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Bank.Application.Interfaces.Repositories
{
    public interface ILoginHistoryRepository
    {
        Task AddAsync(LoginHistory loginHistory);

        Task<IReadOnlyList<LoginHistory>> GetRecentByUserIdAsync(
            int userId,
            int count);
    }
}