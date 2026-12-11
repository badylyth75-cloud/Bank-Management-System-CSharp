using Bank.Application.DTOs.Accounts;
using Bank.Application.Interfaces.Persistence;
using Bank.Application.Interfaces.Repositories;
using Bank.Application.Interfaces.Security;
using Bank.Domain.Entities;
using Bank.Domain.Enums;
using System;
using System.Threading.Tasks;

namespace Bank.Application.Services
{
    public class AccountService
    {
        private readonly IAccountRepository _accountRepository;
        private readonly IClientRepository _clientRepository;
        private readonly ICurrencyRepository _currencyRepository;
        private readonly ITransactionRepository _transactionRepository;
        private readonly IPasswordHasher _passwordHasher;
        private readonly IUnitOfWork _unitOfWork;

        public AccountService(
            IAccountRepository accountRepository,
            IClientRepository clientRepository,
            ICurrencyRepository currencyRepository,
            ITransactionRepository transactionRepository,
            IPasswordHasher passwordHasher,
            IUnitOfWork unitOfWork)
        {
            _accountRepository = accountRepository;
            _clientRepository = clientRepository;
            _currencyRepository = currencyRepository;
            _transactionRepository = transactionRepository;
            _passwordHasher = passwordHasher;
            _unitOfWork = unitOfWork;
        }

        // Open account
        public async Task<int> OpenAccountAsync(OpenAccountDto dto)
        {
            if (string.IsNullOrWhiteSpace(dto.AccountNumber) ||
                string.IsNullOrWhiteSpace(dto.PinCode))
            {
                throw new InvalidOperationException(
                    "Account number and PIN are required.");
            }

            var client =
                await _clientRepository.GetByIdAsync(dto.ClientID);

            if (client == null || client.IsDeleted)
                throw new InvalidOperationException("Client not found.");

            var existingAccount =
                await _accountRepository.GetByClientIdAsync(dto.ClientID);

            if (existingAccount != null)
                throw new InvalidOperationException(
                    "This client already has an account.");

            var accountWithSameNumber =
                await _accountRepository.GetByNumberAsync(
                    dto.AccountNumber.Trim());

            if (accountWithSameNumber != null)
                throw new InvalidOperationException(
                    "Account number already exists.");

            var currency =
                await _currencyRepository.GetByIdAsync(dto.CurrencyID);

            if (currency == null || !currency.IsActive)
                throw new InvalidOperationException(
                    "Currency is not available.");

            if (currency.ExchangeRate <= 0)
                throw new InvalidOperationException(
                    "Currency exchange rate must be greater than zero.");

            var account = new Account
            {
                ClientID = dto.ClientID,
                AccountNumber = dto.AccountNumber.Trim(),
                PinCodeHash =
                    _passwordHasher.HashPassword(dto.PinCode),
                Balance = 0,
                AccountStatus = AccountStatus.Active,
                CreatedAt = DateTime.UtcNow,
                CurrencyID = dto.CurrencyID
            };

            await _accountRepository.AddAsync(account);

            await _unitOfWork.SaveChangesAsync();

            return account.AccountID;
        }

        // Close account
        public async Task CloseAccountAsync(int accountId)
        {
            var account = await _accountRepository.GetByIdAsync(accountId);

            if (account == null)
                throw new InvalidOperationException("Account not found.");

            if (account.AccountStatus == AccountStatus.Closed)
                throw new InvalidOperationException(
                    "Account is already closed.");

            if (account.Balance != 0)
                throw new InvalidOperationException(
                    "Account balance must be zero before closing.");

            account.AccountStatus = AccountStatus.Closed;
            account.ClosedAt = DateTime.UtcNow;

            _accountRepository.Update(account);

            await _unitOfWork.SaveChangesAsync();
        }

        // Freeze account
        public async Task FreezeAccountAsync(int accountId)
        {
            var account = await _accountRepository.GetByIdAsync(accountId);

            if (account == null)
                throw new InvalidOperationException("Account not found.");

            if (account.AccountStatus != AccountStatus.Active)
                throw new InvalidOperationException(
                    "Only active accounts can be frozen.");

            account.AccountStatus = AccountStatus.Frozen;

            _accountRepository.Update(account);

            await _unitOfWork.SaveChangesAsync();
        }

        // Unfreeze account
        public async Task UnfreezeAccountAsync(int accountId)
        {
            var account = await _accountRepository.GetByIdAsync(accountId);

            if (account == null)
                throw new InvalidOperationException("Account not found.");

            if (account.AccountStatus != AccountStatus.Frozen)
                throw new InvalidOperationException(
                    "Only frozen accounts can be unfrozen.");

            account.AccountStatus = AccountStatus.Active;

            _accountRepository.Update(account);

            await _unitOfWork.SaveChangesAsync();
        }

        // Deposit
        public async Task DepositAsync(AccountOperationDto dto)
        {
            ValidateAmount(dto.Amount);

            await using var transaction =
                await _unitOfWork.BeginTransactionAsync();

            try
            {
                var account =
                    await GetActiveAccountAsync(dto.AccountID);

                VerifyPin(dto.PinCode, account.PinCodeHash);

                account.Balance += dto.Amount;

                var bankTransaction = new Transaction
                {
                    TransactionType = TransactionType.Deposit,

                    DestinationAccountID = account.AccountID,
                    DestinationCurrencyID = account.CurrencyID,

                    DestinationAmount = dto.Amount,
                    DestinationBalanceAfter = account.Balance,

                    TransactionDate = DateTime.UtcNow,
                    PerformedByUserID = dto.PerformedByUserID,
                    Description = dto.Description
                };

                _accountRepository.Update(account);

                await _transactionRepository.AddAsync(bankTransaction);

                await _unitOfWork.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // Withdraw
        public async Task WithdrawAsync(AccountOperationDto dto)
        {
            ValidateAmount(dto.Amount);

            await using var transaction =
                await _unitOfWork.BeginTransactionAsync();

            try
            {
                var account =
                    await GetActiveAccountAsync(dto.AccountID);

                VerifyPin(dto.PinCode, account.PinCodeHash);

                if (account.Balance < dto.Amount)
                    throw new InvalidOperationException(
                        "Insufficient account balance.");

                account.Balance -= dto.Amount;

                var bankTransaction = new Transaction
                {
                    TransactionType = TransactionType.Withdraw,

                    SourceAccountID = account.AccountID,
                    SourceCurrencyID = account.CurrencyID,

                    SourceAmount = dto.Amount,
                    SourceBalanceAfter = account.Balance,

                    TransactionDate = DateTime.UtcNow,
                    PerformedByUserID = dto.PerformedByUserID,
                    Description = dto.Description
                };

                _accountRepository.Update(account);

                await _transactionRepository.AddAsync(bankTransaction);

                await _unitOfWork.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        // Transfer
        public async Task TransferAsync(TransferDto dto)
        {
            ValidateAmount(dto.Amount);

            if (dto.SourceAccountID == dto.DestinationAccountID)
                throw new InvalidOperationException(
                    "Source and destination accounts must be different.");

            await using var transaction =
                await _unitOfWork.BeginTransactionAsync();

            try
            {
                var source =
                    await GetActiveAccountAsync(dto.SourceAccountID);

                var destination =
                    await GetActiveAccountAsync(dto.DestinationAccountID);

                VerifyPin(dto.PinCode, source.PinCodeHash);

                if (source.Balance < dto.Amount)
                    throw new InvalidOperationException(
                        "Insufficient account balance.");

                var sourceCurrency =
                    await _currencyRepository.GetByIdAsync(
                        source.CurrencyID);

                var destinationCurrency =
                    await _currencyRepository.GetByIdAsync(
                        destination.CurrencyID);

                if (sourceCurrency == null ||
                    destinationCurrency == null ||
                    !sourceCurrency.IsActive ||
                    !destinationCurrency.IsActive)
                {
                    throw new InvalidOperationException(
                        "One of the account currencies is unavailable.");
                }

                if (sourceCurrency.ExchangeRate <= 0 ||
                    destinationCurrency.ExchangeRate <= 0)
                {
                    throw new InvalidOperationException(
                        "Invalid currency exchange rate.");
                }

                // ExchangeRate = DestinationRate / SourceRate
                decimal exchangeRate =
                    destinationCurrency.ExchangeRate /
                    sourceCurrency.ExchangeRate;

                decimal destinationAmount = Math.Round(
                    dto.Amount * exchangeRate,
                    2,
                    MidpointRounding.AwayFromZero);

                source.Balance -= dto.Amount;
                destination.Balance += destinationAmount;

                var bankTransaction = new Transaction
                {
                    TransactionType = TransactionType.Transfer,

                    SourceAccountID = source.AccountID,
                    DestinationAccountID = destination.AccountID,

                    SourceCurrencyID = source.CurrencyID,
                    DestinationCurrencyID = destination.CurrencyID,

                    SourceAmount = dto.Amount,
                    DestinationAmount = destinationAmount,

                    ExchangeRate = exchangeRate,

                    SourceBalanceAfter = source.Balance,
                    DestinationBalanceAfter = destination.Balance,

                    TransactionDate = DateTime.UtcNow,
                    PerformedByUserID = dto.PerformedByUserID,
                    Description = dto.Description
                };

                _accountRepository.Update(source);
                _accountRepository.Update(destination);

                await _transactionRepository.AddAsync(bankTransaction);

                await _unitOfWork.SaveChangesAsync();

                await transaction.CommitAsync();
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        private async Task<Account> GetActiveAccountAsync(int accountId)
        {
            var account =
                await _accountRepository.GetByIdAsync(accountId);

            if (account == null)
                throw new InvalidOperationException("Account not found.");

            if (account.AccountStatus != AccountStatus.Active)
                throw new InvalidOperationException(
                    "Account is not active.");

            return account;
        }

        private void VerifyPin(string pinCode, string pinCodeHash)
        {
            if (string.IsNullOrWhiteSpace(pinCode) ||
                !_passwordHasher.VerifyPassword(
                    pinCode,
                    pinCodeHash))
            {
                throw new InvalidOperationException(
                    "Invalid account PIN.");
            }
        }

        private static void ValidateAmount(decimal amount)
        {
            if (amount <= 0)
                throw new InvalidOperationException(
                    "Amount must be greater than zero.");
        }
    }
}