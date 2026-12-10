using WebAPI.Models;

namespace WebAPI.Core.IServices
{
    public interface IAuthService
    {
        LoginResponse Login(LoginRequest loginRequest);
    }
}