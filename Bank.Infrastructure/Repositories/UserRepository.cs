
using Bank.Application.Interfaces.Repositories;
using Bank.Domain.Entities;
using Bank.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace Bank.Infrastructure.Repositories
{
    public class UserRepository : IUserRepository
    {
        private DbConnectionFactory _connectionFactory;

        public UserRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        // Get By ID
        public async Task<User?> GetByIdAsync(int userId)
        {
            SqlConnection connection = _connectionFactory.CreateConnection();
            SqlCommand command = null;
            SqlDataReader reader = null;

            try
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT *
                    FROM Users
                    WHERE UserID = @UserID";

                command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@UserID", userId);

                reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return MapUser(reader);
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

        // Get By UserName
        public async Task<User?> GetByUserNameAsync(string userName)
        {
            SqlConnection connection = _connectionFactory.CreateConnection();
            SqlCommand command = null;
            SqlDataReader reader = null;

            try
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT *
                    FROM Users
                    WHERE UserName = @UserName";

                command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@UserName", userName);

                reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return MapUser(reader);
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
        public async Task<IReadOnlyList<User>> GetAllAsync()
        {
            SqlConnection connection = _connectionFactory.CreateConnection();
            SqlCommand command = null;
            SqlDataReader reader = null;

            List<User> users = new List<User>();

            try
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT *
                    FROM Users";

                command = new SqlCommand(query, connection);

                reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    users.Add(MapUser(reader));
                }

                return users;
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

        // Count Active
        public async Task<int> CountActiveAsync()
        {
            SqlConnection connection = _connectionFactory.CreateConnection();
            SqlCommand command = null;

            try
            {
                await connection.OpenAsync();

                string query = @"
                    SELECT COUNT(*)
                    FROM Users
                    WHERE IsDeleted = 0";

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

        // Add User
        public async Task AddAsync(User user)
        {
            SqlConnection connection = _connectionFactory.CreateConnection();
            SqlCommand command = null;

            try
            {
                await connection.OpenAsync();

                string query = @"
                    INSERT INTO Users
                    (
                        PersonID,
                        UserName,
                        PasswordHash,
                        IsDeleted,
                        CreatedAt,
                        DeletedAt
                    )
                    VALUES
                    (
                        @PersonID,
                        @UserName,
                        @PasswordHash,
                        @IsDeleted,
                        @CreatedAt,
                        @DeletedAt
                    )";

                command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@PersonID", user.PersonID);
                command.Parameters.AddWithValue("@UserName", user.UserName);
                command.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
                command.Parameters.AddWithValue("@IsDeleted", user.IsDeleted);
                command.Parameters.AddWithValue("@CreatedAt", user.CreatedAt);

                command.Parameters.AddWithValue(
                    "@DeletedAt",
                    (object?)user.DeletedAt ?? DBNull.Value);

                await command.ExecuteNonQueryAsync();
            }
            finally
            {
                if (command != null)
                    command.Dispose();

                connection.Dispose();
            }
        }

        // Update User
        public void Update(User user)
        {
            SqlConnection connection = _connectionFactory.CreateConnection();
            SqlCommand command = null;

            try
            {
                connection.Open();

                string query = @"
                    UPDATE Users
                    SET
                        UserName = @UserName,
                        PasswordHash = @PasswordHash,
                        IsDeleted = @IsDeleted,
                        DeletedAt = @DeletedAt
                    WHERE UserID = @UserID";

                command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@UserID", user.UserID);
                command.Parameters.AddWithValue("@UserName", user.UserName);
                command.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
                command.Parameters.AddWithValue("@IsDeleted", user.IsDeleted);

                command.Parameters.AddWithValue(
                    "@DeletedAt",
                    (object?)user.DeletedAt ?? DBNull.Value);

                command.ExecuteNonQuery();
            }
            finally
            {
                if (command != null)
                    command.Dispose();

                connection.Dispose();
            }
        }

        // Map User
        private User MapUser(SqlDataReader reader)
        {
            int deletedAtOrdinal = reader.GetOrdinal("DeletedAt");

            return new User
            {
                UserID = reader.GetInt32(reader.GetOrdinal("UserID")),
                PersonID = reader.GetInt32(reader.GetOrdinal("PersonID")),
                UserName = reader.GetString(reader.GetOrdinal("UserName")),
                PasswordHash = reader.GetString(reader.GetOrdinal("PasswordHash")),
                IsDeleted = reader.GetBoolean(reader.GetOrdinal("IsDeleted")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),

                DeletedAt = reader.IsDBNull(deletedAtOrdinal)
                    ? null
                    : reader.GetDateTime(deletedAtOrdinal)
            };
        }
    }
}
