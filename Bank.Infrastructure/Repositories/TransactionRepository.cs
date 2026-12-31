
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
    public class TransactionRepository : ITransactionRepository
    {
        private DbConnectionFactory _connectionFactory;

        public TransactionRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        // Get By ID
        public async Task<Transaction?> GetByIdAsync(long transactionId)
        {
            SqlConnection connection = _connectionFactory.CreateConnection();
            SqlCommand command = null;
            SqlDataReader reader = null;

            try
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT *
                    FROM Transactions
                    WHERE TransactionID = @TransactionID";

                command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@TransactionID", transactionId);

                reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return MapTransaction(reader);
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

        // Get By Account ID
        public async Task<IReadOnlyList<Transaction>> GetByAccountIdAsync(
            int accountId)
        {
            SqlConnection connection = _connectionFactory.CreateConnection();
            SqlCommand command = null;
            SqlDataReader reader = null;

            List<Transaction> transactions = new List<Transaction>();

            try
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT *
                    FROM Transactions
                    WHERE SourceAccountID = @AccountID
                       OR DestinationAccountID = @AccountID
                    ORDER BY TransactionDate DESC";

                command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@AccountID", accountId);

                reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    transactions.Add(MapTransaction(reader));
                }

                return transactions;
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

        // Get Recent
        public async Task<IReadOnlyList<Transaction>> GetRecentAsync(int count)
        {
            SqlConnection connection = _connectionFactory.CreateConnection();
            SqlCommand command = null;
            SqlDataReader reader = null;

            List<Transaction> transactions = new List<Transaction>();

            try
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT TOP (@Count) *
                    FROM Transactions
                    ORDER BY TransactionDate DESC";

                command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@Count", count);

                reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    transactions.Add(MapTransaction(reader));
                }

                return transactions;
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

        // Count
        public async Task<int> CountAsync()
        {
            SqlConnection connection = _connectionFactory.CreateConnection();
            SqlCommand command = null;

            try
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT COUNT(*)
                    FROM Transactions";

                command = new SqlCommand(query, connection);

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

        // Add Transaction
        public async Task AddAsync(Transaction transaction)
        {
            SqlConnection connection = _connectionFactory.CreateConnection();
            SqlCommand command = null;

            try
            {
                await connection.OpenAsync();

                string query = @"
                    INSERT INTO Transactions
                    (
                        TransactionType,
                        SourceAccountID,
                        DestinationAccountID,
                        SourceCurrencyID,
                        DestinationCurrencyID,
                        SourceAmount,
                        DestinationAmount,
                        ExchangeRate,
                        SourceBalanceAfter,
                        DestinationBalanceAfter,
                        TransactionDate,
                        PerformedByUserID,
                        Description
                    )
                    VALUES
                    (
                        @TransactionType,
                        @SourceAccountID,
                        @DestinationAccountID,
                        @SourceCurrencyID,
                        @DestinationCurrencyID,
                        @SourceAmount,
                        @DestinationAmount,
                        @ExchangeRate,
                        @SourceBalanceAfter,
                        @DestinationBalanceAfter,
                        @TransactionDate,
                        @PerformedByUserID,
                        @Description
                    )";

                command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue(
                    "@TransactionType",
                    transaction.TransactionType.ToString());

                command.Parameters.AddWithValue(
                    "@SourceAccountID",
                    (object?)transaction.SourceAccountID ?? DBNull.Value);

                command.Parameters.AddWithValue(
                    "@DestinationAccountID",
                    (object?)transaction.DestinationAccountID ?? DBNull.Value);

                command.Parameters.AddWithValue(
                    "@SourceCurrencyID",
                    (object?)transaction.SourceCurrencyID ?? DBNull.Value);

                command.Parameters.AddWithValue(
                    "@DestinationCurrencyID",
                    (object?)transaction.DestinationCurrencyID ?? DBNull.Value);

                command.Parameters.AddWithValue(
                    "@SourceAmount",
                    (object?)transaction.SourceAmount ?? DBNull.Value);

                command.Parameters.AddWithValue(
                    "@DestinationAmount",
                    (object?)transaction.DestinationAmount ?? DBNull.Value);

                command.Parameters.AddWithValue(
                    "@ExchangeRate",
                    (object?)transaction.ExchangeRate ?? DBNull.Value);

                command.Parameters.AddWithValue(
                    "@SourceBalanceAfter",
                    (object?)transaction.SourceBalanceAfter ?? DBNull.Value);

                command.Parameters.AddWithValue(
                    "@DestinationBalanceAfter",
                    (object?)transaction.DestinationBalanceAfter ?? DBNull.Value);

                command.Parameters.AddWithValue(
                    "@TransactionDate",
                    transaction.TransactionDate);

                command.Parameters.AddWithValue(
                    "@PerformedByUserID",
                    transaction.PerformedByUserID);

                command.Parameters.AddWithValue(
                    "@Description",
                    (object?)transaction.Description ?? DBNull.Value);

                await command.ExecuteNonQueryAsync();
            }
            finally
            {
                if (command != null)
                    command.Dispose();

                connection.Dispose();
            }
        }

        // Map Transaction
        private Transaction MapTransaction(SqlDataReader reader)
        {
            int sourceAccountOrdinal =
                reader.GetOrdinal("SourceAccountID");

            int destinationAccountOrdinal =
                reader.GetOrdinal("DestinationAccountID");

            int sourceCurrencyOrdinal =
                reader.GetOrdinal("SourceCurrencyID");

            int destinationCurrencyOrdinal =
                reader.GetOrdinal("DestinationCurrencyID");

            int sourceAmountOrdinal =
                reader.GetOrdinal("SourceAmount");

            int destinationAmountOrdinal =
                reader.GetOrdinal("DestinationAmount");

            int exchangeRateOrdinal =
                reader.GetOrdinal("ExchangeRate");

            int sourceBalanceOrdinal =
                reader.GetOrdinal("SourceBalanceAfter");

            int destinationBalanceOrdinal =
                reader.GetOrdinal("DestinationBalanceAfter");

            int descriptionOrdinal =
                reader.GetOrdinal("Description");

            return new Transaction
            {
                TransactionID =
                    reader.GetInt64(reader.GetOrdinal("TransactionID")),

                TransactionType =
                    Enum.Parse<TransactionType>(
                        reader.GetString(
                            reader.GetOrdinal("TransactionType"))),

                SourceAccountID =
                    reader.IsDBNull(sourceAccountOrdinal)
                    ? null
                    : reader.GetInt32(sourceAccountOrdinal),

                DestinationAccountID =
                    reader.IsDBNull(destinationAccountOrdinal)
                    ? null
                    : reader.GetInt32(destinationAccountOrdinal),

                SourceCurrencyID =
                    reader.IsDBNull(sourceCurrencyOrdinal)
                    ? null
                    : reader.GetInt32(sourceCurrencyOrdinal),

                DestinationCurrencyID =
                    reader.IsDBNull(destinationCurrencyOrdinal)
                    ? null
                    : reader.GetInt32(destinationCurrencyOrdinal),

                SourceAmount =
                    reader.IsDBNull(sourceAmountOrdinal)
                    ? null
                    : reader.GetDecimal(sourceAmountOrdinal),

                DestinationAmount =
                    reader.IsDBNull(destinationAmountOrdinal)
                    ? null
                    : reader.GetDecimal(destinationAmountOrdinal),

                ExchangeRate =
                    reader.IsDBNull(exchangeRateOrdinal)
                    ? null
                    : reader.GetDecimal(exchangeRateOrdinal),

                SourceBalanceAfter =
                    reader.IsDBNull(sourceBalanceOrdinal)
                    ? null
                    : reader.GetDecimal(sourceBalanceOrdinal),

                DestinationBalanceAfter =
                    reader.IsDBNull(destinationBalanceOrdinal)
                    ? null
                    : reader.GetDecimal(destinationBalanceOrdinal),

                TransactionDate =
                    reader.GetDateTime(
                        reader.GetOrdinal("TransactionDate")),

                PerformedByUserID =
                    reader.GetInt32(
                        reader.GetOrdinal("PerformedByUserID")),

                Description =
                    reader.IsDBNull(descriptionOrdinal)
                    ? null
                    : reader.GetString(descriptionOrdinal)
            };
        }
    }
}
