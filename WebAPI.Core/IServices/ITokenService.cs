using WebAPI.Models;

namespace WebAPI.Core.IServices
{
    public interface ITokenService
    {
        string CreateToken(Customer customer);
    }
}