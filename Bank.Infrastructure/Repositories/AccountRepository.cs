
using Bank.Application.Interfaces.Repositories;
using Bank.Domain.Entities;
using Bank.Domain.Enums;
using Bank.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace Bank.Infrastructure.Repositories
{
    public class AccountRepository : IAccountRepository
    {
        private DbConnectionFactory _connectionFactory;

        public AccountRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        // Get By ID
        public async Task<Account?> GetByIdAsync(int accountId)
        {
            SqlConnection connection = _connectionFactory.CreateConnection();
            SqlCommand command = null;
            SqlDataReader reader = null;

            try
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT *
                    FROM Accounts
                    WHERE AccountID = @AccountID";

                command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@AccountID", accountId);

                reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return MapAccount(reader);
                }

                return null;
            }
            finally
            {
                if (reader != null)
                    reader.Dispose();

                if (command != null)
                    command.Dispose();

                connection.Dispose();
            }
        }

        // Get By Account Number
        public async Task<Account?> GetByNumberAsync(string accountNumber)
        {
            SqlConnection connection = _connectionFactory.CreateConnection();
            SqlCommand command = null;
            SqlDataReader reader = null;

            try
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT *
                    FROM Accounts
                    WHERE AccountNumber = @AccountNumber";

                command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@AccountNumber", accountNumber);

                reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return MapAccount(reader);
                }

                return null;
            }
            finally
            {
                if (reader != null)
                    reader.Dispose();

                if (command != null)
                    command.Dispose();

                connection.Dispose();
            }
        }

        // Get By Client ID
        public async Task<Account?> GetByClientIdAsync(int clientId)
        {
            SqlConnection connection = _connectionFactory.CreateConnection();
            SqlCommand command = null;
            SqlDataReader reader = null;

            try
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT *
                    FROM Accounts
                    WHERE ClientID = @ClientID";

                command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@ClientID", clientId);

                reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return MapAccount(reader);
                }

                return null;
            }
            finally
            {
                if (reader != null)
                    reader.Dispose();

                if (command != null)
                    command.Dispose();

                connection.Dispose();
            }
        }

        // Get All
        public async Task<IReadOnlyList<Account>> GetAllAsync()
        {
            SqlConnection connection = _connectionFactory.CreateConnection();
            SqlCommand command = null;
            SqlDataReader reader = null;

            List<Account> accounts = new List<Account>();

            try
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT *
                    FROM Accounts";

                command = new SqlCommand(query, connection);

                reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    accounts.Add(MapAccount(reader));
                }

                return accounts;
            }
            finally
            {
                if (reader != null)
                    reader.Dispose();

                if (command != null)
                    command.Dispose();

                connection.Dispose();
            }
        }

        // Count By Status
        public async Task<int> CountByStatusAsync(AccountStatus status)
        {
            SqlConnection connection = _connectionFactory.CreateConnection();
            SqlCommand command = null;

            try
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT COUNT(*)
                    FROM Accounts
                    WHERE AccountStatus = @AccountStatus";

                command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue(
                    "@AccountStatus", status.ToString());

                int count = Convert.ToInt32(
                    await command.ExecuteScalarAsync());

                return count;
            }
            finally
            {
                if (command != null)
                    command.Dispose();

                connection.Dispose();
            }
        }

        // Add Account
        public async Task AddAsync(Account account)
        {
            SqlConnection connection = _connectionFactory.CreateConnection();
            SqlCommand command = null;

            try
            {
                await connection.OpenAsync();

                string query = @"
                    INSERT INTO Accounts
                    (
                        ClientID,
                        AccountNumber,
                        PinCodeHash,
                        Balance,
                        AccountStatus,
                        CreatedAt,
                        ClosedAt,
                        CurrencyID
                    )
                    VALUES
                    (
                        @ClientID,
                        @AccountNumber,
                        @PinCodeHash,
                        @Balance,
                        @AccountStatus,
                        @CreatedAt,
                        @ClosedAt,
                        @CurrencyID
                    )";

                command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@ClientID", account.ClientID);
                command.Parameters.AddWithValue("@AccountNumber", account.AccountNumber);
                command.Parameters.AddWithValue("@PinCodeHash", account.PinCodeHash);
                command.Parameters.AddWithValue("@Balance", account.Balance);
                command.Parameters.AddWithValue("@AccountStatus", (int)account.AccountStatus);
                command.Parameters.AddWithValue("@CreatedAt", account.CreatedAt);

                command.Parameters.AddWithValue(
                    "@ClosedAt",
                    (object?)account.ClosedAt ?? DBNull.Value);

                command.Parameters.AddWithValue("@CurrencyID", account.CurrencyID);

                await command.ExecuteNonQueryAsync();
            }
            finally
            {
                if (command != null)
                    command.Dispose();

                connection.Dispose();
            }
        }

        // Update Account
        public void Update(Account account)
        {
            SqlConnection connection = _connectionFactory.CreateConnection();
            SqlCommand command = null;

            try
            {
                connection.Open();

                string query = @"
                    UPDATE Accounts
                    SET
                        AccountNumber = @AccountNumber,
                        PinCodeHash = @PinCodeHash,
                        Balance = @Balance,
                        AccountStatus = @AccountStatus,
                        ClosedAt = @ClosedAt,
                        CurrencyID = @CurrencyID
                    WHERE AccountID = @AccountID";

                command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@AccountID", account.AccountID);
                command.Parameters.AddWithValue("@AccountNumber", account.AccountNumber);
                command.Parameters.AddWithValue("@PinCodeHash", account.PinCodeHash);
                command.Parameters.AddWithValue("@Balance", account.Balance);
                command.Parameters.AddWithValue("@AccountStatus", account.AccountStatus.ToString());

                command.Parameters.AddWithValue(
                    "@ClosedAt",
                    (object?)account.ClosedAt ?? DBNull.Value);

                command.Parameters.AddWithValue("@CurrencyID", account.CurrencyID);

                command.ExecuteNonQuery();
            }
            finally
            {
                if (command != null)
                    command.Dispose();

                connection.Dispose();
            }
        }

        // Map Account
        private Account MapAccount(SqlDataReader reader)
        {
            int closedAtOrdinal = reader.GetOrdinal("ClosedAt");

            return new Account
            {
                AccountID = reader.GetInt32(reader.GetOrdinal("AccountID")),
                ClientID = reader.GetInt32(reader.GetOrdinal("ClientID")),
                AccountNumber = reader.GetString(reader.GetOrdinal("AccountNumber")),
                PinCodeHash = reader.GetString(reader.GetOrdinal("PinCodeHash")),
                Balance = reader.GetDecimal(reader.GetOrdinal("Balance")),

                AccountStatus = Enum.Parse<AccountStatus>(reader.GetString(reader.GetOrdinal("AccountStatus"))),

                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),
                
                ClosedAt = reader.IsDBNull(closedAtOrdinal)
                    ? null
                    : reader.GetDateTime(closedAtOrdinal),

                CurrencyID = reader.GetInt32(reader.GetOrdinal("CurrencyID"))
            };
        }
    }
}
