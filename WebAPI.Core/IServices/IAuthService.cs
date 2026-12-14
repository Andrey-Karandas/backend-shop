using WebAPI.Models.DTOs.Auth;
using WebAPI.Models.Entities;

namespace WebAPI.Core.IServices
{
    public interface IAuthService
    {
        LoginResponse Login(LoginRequest loginRequest);
    }
}