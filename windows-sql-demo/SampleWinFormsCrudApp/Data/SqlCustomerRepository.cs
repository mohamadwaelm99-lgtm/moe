using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Threading.Tasks;

namespace SampleWinFormsCrudApp.Data
{
    public class SqlCustomerRepository
    {
        private readonly string _connectionString;

        public SqlCustomerRepository()
        {
            var settings = ConfigurationManager.ConnectionStrings["DemoDatabase"];
            if (settings == null || string.IsNullOrWhiteSpace(settings.ConnectionString))
            {
                throw new InvalidOperationException("Connection string 'DemoDatabase' was not found. Update App.config with a valid SQL Server connection string.");
            }

            _connectionString = settings.ConnectionString;
        }

        public async Task<IReadOnlyList<Customer>> GetAllAsync()
        {
            var customers = new List<Customer>();

            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(
                "SELECT Id, FullName, Email, DateCreated FROM dbo.Customers ORDER BY Id",
                connection);

            await connection.OpenAsync().ConfigureAwait(false);
            await using var reader = await command.ExecuteReaderAsync(CommandBehavior.CloseConnection).ConfigureAwait(false);

            while (await reader.ReadAsync().ConfigureAwait(false))
            {
                customers.Add(new Customer
                {
                    Id = reader.GetInt32(0),
                    FullName = reader.GetString(1),
                    Email = reader.GetString(2),
                    DateCreated = reader.GetDateTime(3)
                });
            }

            return customers;
        }

        public async Task<int> AddAsync(Customer customer)
        {
            const string sql = @"
                INSERT INTO dbo.Customers (FullName, Email, DateCreated)
                VALUES (@FullName, @Email, SYSDATETIME());
                SELECT CAST(SCOPE_IDENTITY() AS INT);
            ";

            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@FullName", customer.FullName);
            command.Parameters.AddWithValue("@Email", customer.Email);

            await connection.OpenAsync().ConfigureAwait(false);
            var result = await command.ExecuteScalarAsync().ConfigureAwait(false);
            return Convert.ToInt32(result);
        }

        public async Task<int> UpdateAsync(Customer customer)
        {
            const string sql = @"
                UPDATE dbo.Customers
                SET FullName = @FullName,
                    Email = @Email
                WHERE Id = @Id;
            ";

            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@FullName", customer.FullName);
            command.Parameters.AddWithValue("@Email", customer.Email);
            command.Parameters.AddWithValue("@Id", customer.Id);

            await connection.OpenAsync().ConfigureAwait(false);
            return await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }

        public async Task<int> DeleteAsync(int id)
        {
            const string sql = "DELETE FROM dbo.Customers WHERE Id = @Id;";

            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(sql, connection);
            command.Parameters.AddWithValue("@Id", id);

            await connection.OpenAsync().ConfigureAwait(false);
            return await command.ExecuteNonQueryAsync().ConfigureAwait(false);
        }
    }
}
