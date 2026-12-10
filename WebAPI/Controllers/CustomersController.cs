using Exceptions;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Core.IServices;
using WebAPI.Models;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _customerService;

        public CustomersController(ICustomerService customerService)
        {
            _customerService = customerService;
        }

        [HttpPost]
        public IActionResult Create(Customer customer)
        {
            try
            {
                _customerService.CreateCustomer(customer);

                return StatusCode(201, new { message = "Ви успішно зареєструвалися" });
            }
            catch (ValidationException ex)
            {
                return BadRequest(new { errors = ex.Errors });
            }
            catch (DuplicateFieldException ex)
            {
                return Conflict(new { field = ex.Field, message = ex.Message });
            }
        }
    }
}
