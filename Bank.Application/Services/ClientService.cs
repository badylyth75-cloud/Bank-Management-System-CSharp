using Bank.Application.DTOs.Clients;
using Bank.Application.Interfaces.Persistence;
using Bank.Application.Interfaces.Repositories;
using Bank.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace Bank.Application.Services
{
    public class ClientService
    {
        private readonly IPersonRepository _personRepository;
        private readonly IClientRepository _clientRepository;
        private readonly IUnitOfWork _unitOfWork;

        public ClientService(
            IPersonRepository personRepository,
            IClientRepository clientRepository,
            IUnitOfWork unitOfWork)
        {
            _personRepository = personRepository;
            _clientRepository = clientRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<int> AddClientAsync(CreateClientDto dto)
        {
            ValidateName(dto.FirstName, dto.LastName);

            var person = new Person
            {
                FirstName = dto.FirstName.Trim(),
                LastName = dto.LastName.Trim(),
                Phone = dto.Phone,
                Email = dto.Email
            };

            await _personRepository.AddAsync(person);

            var client = new Client
            {
                Person = person,
                IsDeleted = false,
                CreatedAt = DateTime.UtcNow
            };

            await _clientRepository.AddAsync(client);

            await _unitOfWork.SaveChangesAsync();

            return client.ClientID;
        }

        public async Task UpdateClientAsync(UpdateClientDto dto)
        {
            ValidateName(dto.FirstName, dto.LastName);

            var client =
                await _clientRepository.GetByIdAsync(dto.ClientID);

            if (client == null || client.IsDeleted)
                throw new InvalidOperationException("Client not found.");

            client.Person.FirstName = dto.FirstName.Trim();
            client.Person.LastName = dto.LastName.Trim();
            client.Person.Phone = dto.Phone;
            client.Person.Email = dto.Email;

            _personRepository.Update(client.Person);

            await _unitOfWork.SaveChangesAsync();
        }

        public async Task DeleteClientAsync(int clientId)
        {
            var client =
                await _clientRepository.GetByIdAsync(clientId);

            if (client == null || client.IsDeleted)
                throw new InvalidOperationException("Client not found.");

            client.IsDeleted = true;
            client.DeletedAt = DateTime.UtcNow;

            _clientRepository.Update(client);

            await _unitOfWork.SaveChangesAsync();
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
    }
}