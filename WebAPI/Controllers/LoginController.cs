using Microsoft.AspNetCore.Mvc;
using WebAPI.Core.IServices;
using WebAPI.Models.DTOs.Auth;

namespace WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly ILoginService _loginService;

        public LoginController(ILoginService loginService)
        {
            _loginService = loginService;
        }

        [HttpPost]
        public ActionResult<LoginResponse> Login(LoginRequest loginRequest)
        {
            try
            {
                return Ok(_loginService.Login(loginRequest));
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }
    }
}