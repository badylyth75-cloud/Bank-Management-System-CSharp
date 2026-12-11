using Bank.Application.DTOs.Dashboard;
using Bank.Application.Interfaces.Repositories;
using Bank.Domain.Enums;
using System.Threading.Tasks;

namespace Bank.Application.Services
{
    public class DashboardService
    {
        private readonly IClientRepository _clientRepository;
        private readonly IUserRepository _userRepository;
        private readonly IAccountRepository _accountRepository;
        private readonly ITransactionRepository _transactionRepository;

        public DashboardService(
            IClientRepository clientRepository,
            IUserRepository userRepository,
            IAccountRepository accountRepository,
            ITransactionRepository transactionRepository)
        {
            _clientRepository = clientRepository;
            _userRepository = userRepository;
            _accountRepository = accountRepository;
            _transactionRepository = transactionRepository;
        }

        public async Task<DashboardSummaryDto> GetSummaryAsync()
        {
            return new DashboardSummaryDto
            {
                ActiveClients =
                    await _clientRepository.CountActiveAsync(),

                ActiveUsers =
                    await _userRepository.CountActiveAsync(),

                ActiveAccounts =
                    await _accountRepository.CountByStatusAsync(
                        AccountStatus.Active),

                FrozenAccounts =
                    await _accountRepository.CountByStatusAsync(
                        AccountStatus.Frozen),

                ClosedAccounts =
                    await _accountRepository.CountByStatusAsync(
                        AccountStatus.Closed),

                TotalTransactions =
                    await _transactionRepository.CountAsync()
            };
        }
    }
}