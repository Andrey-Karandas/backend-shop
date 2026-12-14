using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using WebAPI.Core.IServices;
using WebAPI.DataAccess.Repository.IRepository;
using WebAPI.Models.Entities;
using WebAPI.Models.DTOs.Auth;

namespace WebAPI.Core
{
    public class LoginService : ILoginService
    {
        private readonly ILoginRepository _loginRepository;
        private readonly ITokenService _tokenService;

        public LoginService(ILoginRepository loginRepository, ITokenService tokenService)
        {
            _loginRepository = loginRepository;
            _tokenService = tokenService;
        }

        public LoginResponse Login(LoginRequest loginRequest)
        {
            ArgumentNullException.ThrowIfNull(loginRequest);

            if (string.IsNullOrWhiteSpace(loginRequest.Email) ||
                string.IsNullOrWhiteSpace(loginRequest.Password))
            {
                throw new UnauthorizedAccessException("Invalid email or password.");
            }

            Customer customer = _loginRepository.GetCustomerByEmail(loginRequest.Email);

            if (customer is null ||
                !string.Equals(customer.Password, loginRequest.Password, StringComparison.Ordinal))
            {
                throw new UnauthorizedAccessException("Invalid email or password.");
            }

            return new LoginResponse
            {
                Token = _tokenService.CreateToken(customer)
            };
        }
    }
}