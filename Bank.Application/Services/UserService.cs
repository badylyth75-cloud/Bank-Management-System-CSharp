using Bank.Application.Interfaces.Repositories;
using Bank.Application.Interfaces.Security;
using Bank.Application.Interfaces.Persistence;
using Bank.Application.DTOs.Users;
using Bank.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace Bank.Application.Services
{
    public class UserService
    {
        private readonly IPersonRepository _personRepository;
        private readonly IUserRepository _userRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IUnitOfWork _unitOfWork;

        public UserService(
            IPersonRepository personRepository,
            IUserRepository userRepository,
            IPasswordHasher passwordHasher,
            IUnitOfWork unitOfWork)
        {
            _personRepository = personRepository;
            _userRepository = userRepository;
            _passwordHasher = passwordHasher;
            _unitOfWork = unitOfWork;
        }

        private static void ValidateName(
            string firstName,
            string lastName)
        {
            if (string.IsNullOrWhiteSpace(firstName) ||
                string.IsNullOrWhiteSpace(lastName))
            {
                throw new InvalidOperationException(
                    "First name and last name are required.");
            }
        }

        private static void ValidateUserData(
            string firstName,
            string lastName,
            string userName,
            string password)
        {
            ValidateName(firstName, lastName);

            if (string.IsNullOrWhiteSpace(userName))
            {
                throw new InvalidOperationException(
                    "Username is required.");
            }

            if (string.IsNullOrWhiteSpace(password))
            {
                throw new InvalidOperationException(
                    "Password is required.");
            }
        }

        public async Task<int> AddUserAsync(CreateUserDto dto)
        {
            ValidateUserData(
                dto.FirstName,
                dto.LastName,
                dto.UserName,
                dto.Password);

            var existingUser =
                await _userRepository.GetByUserNameAsync(
                    dto.UserName.Trim());

            if (existingUser != null)
            {
                throw new InvalidOperationException(
                    "Username already exists.");
            }

            var person = new Person
            {
                FirstName = dto.FirstName.Trim(),
                LastName = dto.LastName.Trim(),
                Phone = dto.Phone,
                Email = dto.Email
            };

            await _personRepository.AddAsync(person);

            var user = new User
            {
                Person = person,
                UserName = dto.UserName.Trim(),
                PasswordHash = _passwordHasher.HashPassword(dto.Password),
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow
            };

            await _userRepository.AddAsync(user);

            await _unitOfWork.SaveChangesAsync();

            return user.UserID;
        }

        public async Task UpdateUserAsync(UpdateUserDto dto)
        {
            ValidateName(dto.FirstName, dto.LastName);

            if (string.IsNullOrWhiteSpace(dto.UserName))
            {
                throw new InvalidOperationException(
                    "Username is required.");
            }

            var user = await _userRepository.GetByIdAsync(dto.UserID);

            if (user == null || user.IsDeleted)
            {
                throw new InvalidOperationException(
                    "User not found.");
            }

            var existingUser =
                await _userRepository.GetByUserNameAsync(
                    dto.UserName.Trim());

            if (existingUser != null &&
                existingUser.UserID != user.UserID)
            {
                throw new InvalidOperationException(
                    "Username is already in use.");
            }

            user.Person.FirstName = dto.FirstName.Trim();
            user.Person.LastName = dto.LastName.Trim();
            user.Person.Phone = dto.Phone;
            user.Person.Email = dto.Email;

            user.UserName = dto.UserName.Trim();

            _personRepository.Update(user.Person);
            _userRepository.Update(user);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteUserAsync(int userId)
        {
            var user = await _userRepository.GetByIdAsync(userId);

            if (user == null || user.IsDeleted)
            {
                throw new InvalidOperationException(
                    "User not found.");
            }

            user.IsDeleted = true;
            user.DeletedAt = DateTime.UtcNow;

            _userRepository.Update(user);

            await _unitOfWork.SaveChangesAsync();
        }
    }
}