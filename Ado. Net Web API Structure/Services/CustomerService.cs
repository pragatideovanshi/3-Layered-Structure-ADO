// Services/CustomerService.cs
using Ado._NET_Web_API.Data;
using Ado._Net_Web_API_Structure.Models;

namespace Ado._NET_Web_API.Services
{
    public class CustomerService
    {
        private readonly CustomerDb _repository;

        public CustomerService(CustomerDb repository)
        {
            _repository = repository;
        }

        public int InsertCustomer(Customer customer) => _repository.InsertCustomer(customer);

        public Customer? GetCustomerById(int id) => _repository.GetCustomerById(id);

        public List<Customer> GetAllCustomers() => _repository.GetAllCustomers();

        public int GetCustomerCount() => _repository.GetCustomerCount();

        public void DeleteAllCustomers() => _repository.DeleteAllCustomers();
    }
}
