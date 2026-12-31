
using Bank.Application.Interfaces.Repositories;
using Bank.Domain.Entities;
using Bank.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace Bank.Infrastructure.Repositories
{
    public class CurrencyRepository : ICurrencyRepository
    {
        private DbConnectionFactory _connectionFactory;

        public CurrencyRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        // Get By ID
        public async Task<Currency?> GetByIdAsync(int currencyId)
        {
            SqlConnection connection = _connectionFactory.CreateConnection();
            SqlCommand command = null;
            SqlDataReader reader = null;

            try
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT *
                    FROM Currencies
                    WHERE CurrencyId = @CurrencyId";

                command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@CurrencyId", currencyId);

                reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return MapCurrency(reader);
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

        // Get By Code
        public async Task<Currency?> GetByCodeAsync(string currencyCode)
        {
            SqlConnection connection = _connectionFactory.CreateConnection();
            SqlCommand command = null;
            SqlDataReader reader = null;

            try
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT *
                    FROM Currencies
                    WHERE CurrencyCode = @CurrencyCode";

                command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@CurrencyCode", currencyCode);

                reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return MapCurrency(reader);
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
        public async Task<IReadOnlyList<Currency>> GetAllAsync()
        {
            SqlConnection connection = _connectionFactory.CreateConnection();
            SqlCommand command = null;
            SqlDataReader reader = null;

            List<Currency> currencies = new List<Currency>();

            try
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT *
                    FROM Currencies";

                command = new SqlCommand(query, connection);

                reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    currencies.Add(MapCurrency(reader));
                }

                return currencies;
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

        // Get All Active
        public async Task<IReadOnlyList<Currency>> GetAllActiveAsync()
        {
            SqlConnection connection = _connectionFactory.CreateConnection();
            SqlCommand command = null;
            SqlDataReader reader = null;

            List<Currency> currencies = new List<Currency>();

            try
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT *
                    FROM Currencies
                    WHERE IsActive = 1";

                command = new SqlCommand(query, connection);

                reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    currencies.Add(MapCurrency(reader));
                }

                return currencies;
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

        // Add Currency
        public async Task AddAsync(Currency currency)
        {
            SqlConnection connection = _connectionFactory.CreateConnection();
            SqlCommand command = null;

            try
            {
                await connection.OpenAsync();

                string query = @"
                    INSERT INTO Currencies
                    (
                        CountryName,
                        CurrencyCode,
                        CurrencyName,
                        ExchangeRate,
                        IsActive
                    )
                    VALUES
                    (
                        @CountryName,
                        @CurrencyCode,
                        @CurrencyName,
                        @ExchangeRate,
                        @IsActive
                    )";

                command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@CountryName", currency.CountryName);
                command.Parameters.AddWithValue("@CurrencyCode", currency.CurrencyCode);
                command.Parameters.AddWithValue("@CurrencyName", currency.CurrencyName);
                command.Parameters.AddWithValue("@ExchangeRate", currency.ExchangeRate);
                command.Parameters.AddWithValue("@IsActive", currency.IsActive);

                await command.ExecuteNonQueryAsync();
            }
            finally
            {
                if (command != null)
                    command.Dispose();

                connection.Dispose();
            }
        }

        // Update Currency
        public void Update(Currency currency)
        {
            SqlConnection connection = _connectionFactory.CreateConnection();
            SqlCommand command = null;

            try
            {
                connection.Open();

                string query = @"
                    UPDATE Currencies
                    SET
                        CountryName = @CountryName,
                        CurrencyCode = @CurrencyCode,
                        CurrencyName = @CurrencyName,
                        ExchangeRate = @ExchangeRate,
                        IsActive = @IsActive
                    WHERE CurrencyId = @CurrencyId";

                command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@CurrencyId", currency.CurrencyId);
                command.Parameters.AddWithValue("@CountryName", currency.CountryName);
                command.Parameters.AddWithValue("@CurrencyCode", currency.CurrencyCode);
                command.Parameters.AddWithValue("@CurrencyName", currency.CurrencyName);
                command.Parameters.AddWithValue("@ExchangeRate", currency.ExchangeRate);
                command.Parameters.AddWithValue("@IsActive", currency.IsActive);

                command.ExecuteNonQuery();
            }
            finally
            {
                if (command != null)
                    command.Dispose();

                connection.Dispose();
            }
        }

        // Map Currency
        private Currency MapCurrency(SqlDataReader reader)
        {
            return new Currency
            {
                CurrencyId = reader.GetInt32(reader.GetOrdinal("CurrencyId")),
                CountryName = reader.GetString(reader.GetOrdinal("CountryName")),
                CurrencyCode = reader.GetString(reader.GetOrdinal("CurrencyCode")),
                CurrencyName = reader.GetString(reader.GetOrdinal("CurrencyName")),
                ExchangeRate = reader.GetDecimal(reader.GetOrdinal("ExchangeRate")),
                IsActive = reader.GetBoolean(reader.GetOrdinal("IsActive"))
            };
        }
    }
}
