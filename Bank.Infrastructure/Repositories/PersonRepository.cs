
using Bank.Application.Interfaces.Repositories;
using Bank.Domain.Entities;
using Bank.Infrastructure.Data;
using System;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace Bank.Infrastructure.Repositories
{
    public class PersonRepository : IPersonRepository
    {
        private DbConnectionFactory _connectionFactory;

        public PersonRepository(DbConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<Person?> GetByIdAsync(int PersonId)
        {
            SqlConnection connection = _connectionFactory.CreateConnection();

            try
            {
                await connection.OpenAsync();

                string query = @"
                        select PersonID,FirstName,LastName,Phone,Email 
                        from Persons where PersonID=@PetsonID";


                SqlCommand command = new SqlCommand(query, connection);

                try
                {
                    command.Parameters.AddWithValue("@PersonID", PersonId);

                    SqlDataReader reader = await command.ExecuteReaderAsync();

                    try
                    {
                        if (await reader.ReadAsync())
                        {
                            return new Person
                            {
                                PersonId = reader.GetInt32(reader.GetOrdinal("PersonID")),

                                FirstName = reader.GetString(reader.GetOrdinal("FirstName")),

                                LastName = reader.GetString(reader.GetOrdinal("LastName")),

                                Phone = reader.IsDBNull(reader.GetOrdinal("Phone")) ? null: reader.GetString(reader.GetOrdinal("Phone")),
                                Email = reader.IsDBNull(reader.GetOrdinal("Email")) ? null: reader.GetString(reader.GetOrdinal("Email"))
                            };
                        }

                        return null;
                    }
                    finally
                    {
                        reader.Close();
                        reader.Dispose();
                    }
                }
                finally
                {
                    command.Dispose();
                }
            }
            finally
            {
                connection.Close();
                connection.Dispose();
            }
        }


        public async Task<int> AddAsync(Person person)
        {
            SqlConnection connection = _connectionFactory.CreateConnection();
            SqlCommand command = null;

            try
            {
                await connection.OpenAsync();

                string query = @"
            INSERT INTO Persons (FirstName, LastName, Phone, Email)
            VALUES (@FirstName, @LastName, @Phone, @Email);

            SELECT CAST(SCOPE_IDENTITY() AS INT);";

                command = new SqlCommand(query, connection);

                command.Parameters.AddWithValue("@FirstName", person.FirstName);
                command.Parameters.AddWithValue("@LastName", person.LastName);
                command.Parameters.AddWithValue("@Phone",
                    (object?)person.Phone ?? DBNull.Value);
                command.Parameters.AddWithValue("@Email",
                    (object?)person.Email ?? DBNull.Value);

                int personId = Convert.ToInt32(
                    await command.ExecuteScalarAsync());

                return personId;
            }
            finally
            {
                if (command != null)
                    command.Dispose();

                connection.Dispose();
            }
        }

        public void Update(Person person)
        {
            SqlConnection connection = _connectionFactory.CreateConnection();

            try
            {
                connection.Open();


                string query = @"update Persons set FirstName=@FirstName,
                                                    LastName=@LastName,
                                                    Phone =@Phone,
                                                    Email=@Email
                                                where PersonID=@PersonID";

                SqlCommand command = new SqlCommand(query, connection);

                try
                {
                    command.Parameters.AddWithValue("@PersonID", person.PersonId);
                    command.Parameters.AddWithValue("@FirstName", person.FirstName);
                    command.Parameters.AddWithValue("@LastName", person.LastName);
                    command.Parameters.AddWithValue("@Phone", (object?)person.Phone ?? DBNull.Value);
                    command.Parameters.AddWithValue("@Email", (object?)person.Email ?? DBNull.Value);

                    command.ExecuteNonQuery();
                }
                finally
                {
                    command.Dispose();
                }
            }
            finally
            {
                connection.Close();
                connection.Dispose();
            }
        }
    }
}
