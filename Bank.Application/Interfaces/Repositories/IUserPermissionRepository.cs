using Bank.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Bank.Application.Interfaces.Repositories
{
    public interface IUserPermissionRepository
    {
        Task<IReadOnlyList<UserPermission>> GetByUserIdAsync(
            int userId);

        Task<bool> HasPermissionAsync(
            int userId,
            string permissionName);

        Task<bool> ExistsAsync(
            int userId,
            int permissionId);

        Task AddAsync(UserPermission userPermission);

        Task DeleteAsync(int userId, int permissionId);
    }
}