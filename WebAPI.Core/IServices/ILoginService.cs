using WebAPI.Models.DTOs.Auth;

namespace WebAPI.Core.IServices
{
    public interface ILoginService
    {
        LoginResponse Login(LoginRequest loginRequest);
    }
}