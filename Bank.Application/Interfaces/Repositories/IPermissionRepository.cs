using Bank.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Bank.Application.Interfaces.Repositories
{
    public interface IPermissionRepository
    {
        Task<Permission?> GetByIdAsync(int permissionId);

        Task<Permission?> GetByNameAsync(string permissionName);

        Task<IReadOnlyList<Permission>> GetAllAsync();
    }
}