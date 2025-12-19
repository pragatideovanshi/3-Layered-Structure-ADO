// Data/CustomerRepository.cs
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Configuration;
using Ado._Net_Web_API_Structure.Models;

namespace Ado._NET_Web_API.Data
{
    public class CustomerDb
    {
        private readonly string _connectionString;

        // Inject IConfiguration directly
        public CustomerDb(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection");
        }

        public int InsertCustomer(Customer customer)
        {
            using var con = new SqlConnection(_connectionString);
            con.Open();

            string query = "INSERT INTO Customers (Name, Email) VALUES (@Name, @Email)";
            using var cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Name", customer.Name);
            cmd.Parameters.AddWithValue("@Email", customer.Email);

            return cmd.ExecuteNonQuery();
        }

        public Customer? GetCustomerById(int id)
        {
            using var con = new SqlConnection(_connectionString);
            con.Open();

            string query = "SELECT CustomerId, Name, Email FROM Customers WHERE CustomerId = @Id";
            using var cmd = new SqlCommand(query, con);
            cmd.Parameters.AddWithValue("@Id", id);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                return new Customer
                {
                    Id = reader.GetInt32(reader.GetOrdinal("CustomerId")),
                    Name = reader.GetString(reader.GetOrdinal("Name")),
                    Email = reader.GetString(reader.GetOrdinal("Email"))
                };
            }

            return null;
        }

        public List<Customer> GetAllCustomers()
        {
            var customers = new List<Customer>();
            using var con = new SqlConnection(_connectionString);
            con.Open();

            string query = "SELECT CustomerId, Name, Email FROM Customers";
            using var cmd = new SqlCommand(query, con);
            using var reader = cmd.ExecuteReader();

            while (reader.Read())
            {
                customers.Add(new Customer
                {
                    Id = reader.GetInt32(reader.GetOrdinal("CustomerId")),
                    Name = reader.GetString(reader.GetOrdinal("Name")),
                    Email = reader.GetString(reader.GetOrdinal("Email"))
                });
            }
            return customers;
        }

        public int GetCustomerCount()
        {
            using var con = new SqlConnection(_connectionString);
            con.Open();

            string query = "SELECT COUNT(*) FROM Customers";
            using var cmd = new SqlCommand(query, con);
            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        public void DeleteAllCustomers()
        {
            using var con = new SqlConnection(_connectionString);
            con.Open();

            string query = "TRUNCATE TABLE Customers";
            using var cmd = new SqlCommand(query, con);
            cmd.ExecuteNonQuery();
        }
    }
}
