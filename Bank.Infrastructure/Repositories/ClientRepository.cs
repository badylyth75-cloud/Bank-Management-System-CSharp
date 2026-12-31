
using Bank.Application.Interfaces.Repositories;
using Bank.Domain.Entities;
using Bank.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace Bank.Infrastructure.Repositories
{
    public class ClientRepository : IClientRepository
    {
        private DbConnectionFactory _connectionFactory;

        public ClientRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        // جلب عميل باستخدام ClientID
        public async Task<Client?> GetByIdAsync(int clientId)
        {
            SqlConnection connection = _connectionFactory.CreateConnection();
            SqlCommand command = null;
            SqlDataReader reader = null;

            try
            {
                await connection.OpenAsync();

                string query = @"
                    select
                        c.ClientID,
                        c.PersonID,
                        c.IsDeleted,
                        c.CreatedAt,
                        c.DeletedAt,
                        p.PersonID,
                        p.FirstName,
                        p.LastName,
                        p.Phone,
                        p.Email
                    FROM Clients c
                    inner join Persons p on c.PersonID = p.PersonID
                    where c.ClientID = @ClientID";

                command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@ClientID", clientId);

                reader = await command.ExecuteReaderAsync();

                if (await reader.ReadAsync())
                {
                    return MapClient(reader);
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

 
        // جلب جميع العملاء
        public async Task<IReadOnlyList<Client>> GetAllAsync()
        {
            SqlConnection connection = _connectionFactory.CreateConnection();
            SqlCommand command = null;
            SqlDataReader reader = null;

            List<Client> clients = new List<Client>();

            try
            {
                await connection.OpenAsync();

                string query = @"
                    select
                        c.ClientID,
                        c.PersonID,
                        c.IsDeleted,
                        c.CreatedAt,
                        c.DeletedAt,
                        p.PersonID,
                        p.FirstName,
                        p.LastName,
                        p.Phone,
                        p.Email
                    from Clients c
                    inner join Persons p on c.PersonID = p.PersonID";


                command = new SqlCommand(query, connection);

                reader = await command.ExecuteReaderAsync();

                while (await reader.ReadAsync())
                {
                    clients.Add(MapClient(reader));
                }

                return clients;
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

        // حساب عدد العملاء غير المحذوفين
        public async Task<int> CountActiveAsync()
        {
            SqlConnection connection = _connectionFactory.CreateConnection();
            SqlCommand command = null;

            try
            {
                await connection.OpenAsync();

                string query = @"
                    select COUNT(*)
                    from Clients
                    where IsDeleted = 0";

                command = new SqlCommand(query, connection);

                object result = await command.ExecuteScalarAsync();

                return Convert.ToInt32(result);
            }
            finally
            {
                if (command != null)
                    command.Dispose();

                connection.Dispose();
            }
        }

        // إضافة عميل جديد

        public async Task<int> AddAsync(Client client)
        {
            SqlConnection connection = _connectionFactory.CreateConnection();
            SqlCommand command = null;

            try
            {
                await connection.OpenAsync();

                string query = @"
            INSERT INTO Clients
                (PersonID, IsDeleted, CreatedAt, DeletedAt)
            VALUES
                (@PersonID, @IsDeleted, @CreatedAt, @DeletedAt);

            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@PersonID", client.PersonID);
                command.Parameters.AddWithValue("@IsDeleted", client.IsDeleted);
                command.Parameters.AddWithValue("@CreatedAt", client.CreatedAt);
                command.Parameters.AddWithValue(
                    "@DeletedAt",
                    (object?)client.DeletedAt ?? DBNull.Value);

                int clientId = Convert.ToInt32(
                    await command.ExecuteScalarAsync());

                return clientId;
            }
            finally
            {
                if (command != null)
                    command.Dispose();

                connection.Dispose();
            }
        }


        // تعديل حالة العميل
        public void Update(Client client)
        {
            SqlConnection connection = _connectionFactory.CreateConnection();
            SqlCommand command = null;

            try
            {
                connection.Open();

                string query = @"
                    UPDATE Clients
                    SET IsDeleted = @IsDeleted,
                        DeletedAt = @DeletedAt
                    WHERE ClientID = @ClientID";

                command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@ClientID", client.ClientID);
                command.Parameters.AddWithValue("@IsDeleted", client.IsDeleted);
                command.Parameters.AddWithValue(
                    "@DeletedAt",
                    (object?)client.DeletedAt ?? DBNull.Value);

                command.ExecuteNonQuery();
            }
            finally
            {
                if (command != null)
                    command.Dispose();

                connection.Dispose();
            }
        }

        // تحويل بيانات SQL إلى كائن Client
        private Client MapClient(SqlDataReader reader)
        {
            int personIdOrdinal = reader.GetOrdinal("PersonID");
            int phoneOrdinal = reader.GetOrdinal("Phone");
            int emailOrdinal = reader.GetOrdinal("Email");
            int deletedAtOrdinal = reader.GetOrdinal("DeletedAt");

            return new Client
            {
                ClientID = reader.GetInt32(reader.GetOrdinal("ClientID")),
                PersonID = reader.GetInt32(reader.GetOrdinal("PersonID")),
                IsDeleted = reader.GetBoolean(reader.GetOrdinal("IsDeleted")),
                CreatedAt = reader.GetDateTime(reader.GetOrdinal("CreatedAt")),

                DeletedAt = reader.IsDBNull(deletedAtOrdinal)? null : reader.GetDateTime(deletedAtOrdinal),

                Person = new Person
                {
                    PersonId = reader.GetInt32(personIdOrdinal),
                    FirstName = reader.GetString(reader.GetOrdinal("FirstName")),
                    LastName = reader.GetString(reader.GetOrdinal("LastName")),

                    Phone = reader.IsDBNull(phoneOrdinal)? null: reader.GetString(phoneOrdinal),
                    Email = reader.IsDBNull(emailOrdinal)? null: reader.GetString(emailOrdinal)
                }
            };
        }
    }
}
