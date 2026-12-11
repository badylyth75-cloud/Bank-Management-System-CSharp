using Bank.Application.DTOs.Authentication;
using Bank.Application.Interfaces.Persistence;
using Bank.Application.Interfaces.Repositories;
using Bank.Application.Interfaces.Security;
using Bank.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace Bank.Application.Services
{
    public class AuthenticationService
    {
        private readonly IUserRepository _userRepository;
        private readonly ILoginHistoryRepository _loginHistoryRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IUnitOfWork _unitOfWork;

        public AuthenticationService(
            IUserRepository userRepository,
            ILoginHistoryRepository loginHistoryRepository,
            IPasswordHasher passwordHasher,
            IUnitOfWork unitOfWork)
        {
            _userRepository = userRepository;
            _loginHistoryRepository = loginHistoryRepository;
            _passwordHasher = passwordHasher;
            _unitOfWork = unitOfWork;
        }

        public async Task<LoginResultDto> LoginAsync(
            LoginRequestDto dto)
        {
            string userName = dto.UserName?.Trim() ?? string.Empty;

            var user =
                await _userRepository.GetByUserNameAsync(userName);

            bool isSuccessful =
                user != null &&
                !user.IsDeleted &&
                !string.IsNullOrWhiteSpace(dto.Password) &&
                _passwordHasher.VerifyPassword(
                    dto.Password,
                    user.PasswordHash);

            var history = new LoginHistory
            {
                UserID = user?.UserID,
                UserNameAttempted = userName,
                LoginDate = DateTime.UtcNow,
                IsSuccessful = isSuccessful
            };

            await _loginHistoryRepository.AddAsync(history);

            await _unitOfWork.SaveChangesAsync();

            if (!isSuccessful)
            {
                return new LoginResultDto
                {
                    IsSuccessful = false,
                    Message = "Invalid username or password."
                };
            }

            return new LoginResultDto
            {
                IsSuccessful = true,
                UserID = user!.UserID,
                UserName = user.UserName,
                Message = "Login successful."
            };
        }
    }
}