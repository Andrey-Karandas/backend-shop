using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using WebAPI.Core.IServices;
using WebAPI.DataAccess.Repository.IRepository;
using WebAPI.Models;

namespace WebAPI.Core
{
    public class AuthService : IAuthService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly ITokenService _tokenService;

        public AuthService(ICustomerRepository customerRepository, ITokenService tokenService)
        {
            _customerRepository = customerRepository;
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

            Customer? customer = _customerRepository.GetCustomerByEmail(loginRequest.Email);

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