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
        private readonly IConfiguration _configuration;

        public AuthService(
            ICustomerRepository customerRepository,
            IConfiguration configuration)
        {
            _customerRepository = customerRepository;
            _configuration = configuration;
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
                !IsPasswordValid(customer, loginRequest.Password))
            {
                throw new UnauthorizedAccessException("Invalid email or password.");
            }

            return new LoginResponse
            {
                Token = CreateToken(customer)
            };
        }

        private static bool IsPasswordValid(Customer customer, string password)
        {
            return string.Equals(customer.Password, password, StringComparison.Ordinal);
        }

        private string CreateToken(Customer customer)
        {
            string key = _configuration["Jwt:Key"]
                ?? throw new InvalidOperationException("JWT key is not configured.");

            string issuer = _configuration["Jwt:Issuer"]
                ?? throw new InvalidOperationException("JWT issuer is not configured.");

            string audience = _configuration["Jwt:Audience"]
                ?? throw new InvalidOperationException("JWT audience is not configured.");

            string expiresInMinutesValue =
                _configuration["Jwt:ExpiresInMinutes"] ?? "60";

            if (!int.TryParse(expiresInMinutesValue, out int expiresInMinutes) ||
                expiresInMinutes <= 0)
            {
                throw new InvalidOperationException(
                    "Jwt:ExpiresInMinutes must be a positive integer.");
            }

            if (Encoding.UTF8.GetByteCount(key) < 32)
            {
                throw new InvalidOperationException(
                    "JWT key must contain at least 32 bytes.");
            }

            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, customer.Id.ToString()),
                new(JwtRegisteredClaimNames.Email, customer.Email),
                new(ClaimTypes.NameIdentifier, customer.Id.ToString()),
                new(ClaimTypes.Email, customer.Email)
            };

            var securityKey = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(key));

            var credentials = new SigningCredentials(
                securityKey,
                SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(expiresInMinutes),
                signingCredentials: credentials);

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}