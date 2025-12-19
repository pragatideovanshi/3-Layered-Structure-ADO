// Controllers/CustomerController.cs
using Microsoft.AspNetCore.Mvc;
using Ado._NET_Web_API.Services;
using Ado._Net_Web_API_Structure.Models;

namespace Ado._NET_Web_API.Controllers
{
    [ApiController]
    [Route("api/[controller]/[action]")]
    public class CustomerController : ControllerBase
    {
        private readonly CustomerService _service;

        public CustomerController(CustomerService service)
        {
            _service = service;
        }

        [HttpPost]
        public IActionResult InsertCustomer(Customer customer)
        {
            int rows = _service.InsertCustomer(customer);
            return Ok(new { Message = "Customer inserted successfully!", RowsInserted = rows });
        }

        [HttpGet("{id}")]
        public IActionResult GetCustomerById(int id)
        {
            var customer = _service.GetCustomerById(id);
            return customer != null ? Ok(customer) : NotFound($"No record found for ID {id}");
        }

        [HttpGet]
        public IActionResult GetAllCustomers()
        {
            var customers = _service.GetAllCustomers();
            return Ok(customers);
        }

        [HttpGet("count")]
        public IActionResult GetCustomerCount()
        {
            int count = _service.GetCustomerCount();
            return Ok($"Total customers = {count}");
        }

        [HttpDelete("delete-all")]
        public IActionResult DeleteAllCustomers()
        {
            _service.DeleteAllCustomers();
            return Ok("All customers deleted successfully!");
        }
    }
}
