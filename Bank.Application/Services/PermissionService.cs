using Bank.Application.DTOs.Permissions;
using Bank.Application.Interfaces.Persistence;
using Bank.Application.Interfaces.Repositories;
using Bank.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Bank.Application.Services
{
    public class PermissionService
    {
        private readonly IUserRepository _userRepository;
        private readonly IPermissionRepository _permissionRepository;
        private readonly IUserPermissionRepository _userPermissionRepository;
        private readonly IUnitOfWork _unitOfWork;

        public PermissionService(
            IUserRepository userRepository,
            IPermissionRepository permissionRepository,
            IUserPermissionRepository userPermissionRepository,
            IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _permissionRepository = permissionRepository;
            _userPermissionRepository = userPermissionRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task GrantPermissionAsync(
            GrantPermissionDto dto)
        {
            var user =
                await _userRepository.GetByIdAsync(dto.UserID);

            if (user == null || user.IsDeleted)
                throw new InvalidOperationException("User not found.");

            var permission =
                await _permissionRepository.GetByIdAsync(
                    dto.PermissionID);

            if (permission == null)
                throw new InvalidOperationException(
                    "Permission not found.");

            bool alreadyExists =
                await _userPermissionRepository.ExistsAsync(
                    dto.UserID,
                    dto.PermissionID);

            if (alreadyExists)
                throw new InvalidOperationException(
                    "User already has this permission.");

            var userPermission = new UserPermission
            {
                UserID = dto.UserID,
                PermissionID = dto.PermissionID,
                GrantedAt = DateTime.UtcNow,
                GrantedByUserID = dto.GrantedByUserID
            };

            await _userPermissionRepository.AddAsync(userPermission);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task RevokePermissionAsync(
            int userId,
            int permissionId)
        {
            bool exists =
                await _userPermissionRepository.ExistsAsync(
                    userId,
                    permissionId);

            if (!exists)
                throw new InvalidOperationException(
                    "User does not have this permission.");

            await _userPermissionRepository.DeleteAsync(
                userId,
                permissionId);

            await _unitOfWork.SaveChangesAsync();
        }

        public Task<bool> HasPermissionAsync(
            int userId,
            string permissionName)
        {
            return _userPermissionRepository.HasPermissionAsync(
                userId,
                permissionName);
        }

        public Task<IReadOnlyList<UserPermission>>
            GetUserPermissionsAsync(int userId)
        {
            return _userPermissionRepository.GetByUserIdAsync(userId);
        }
    }
}