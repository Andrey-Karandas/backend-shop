using WebAPI.Models.Entities;

namespace WebAPI.Core.IServices
{
    public interface ITokenService
    {
        string CreateToken(Customer customer);
    }
}