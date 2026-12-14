using Exceptions;
using Microsoft.AspNetCore.Mvc;
using WebAPI.Core.IServices;
using WebAPI.Models.Entities;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegisterController : ControllerBase
    {
        private readonly IRegisterService _registerService;

        public RegisterController(IRegisterService registerService)
        {
            _registerService = registerService;
        }

        [HttpPost]
        public IActionResult Create(Customer customer)
        {
            try
            {
                _registerService.CreateCustomer(customer);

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