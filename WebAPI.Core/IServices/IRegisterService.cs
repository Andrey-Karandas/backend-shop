using WebAPI.Models.Entities;

namespace WebAPI.Core.IServices
{
    public interface IRegisterService
    {
        bool CreateCustomer(Customer customer);
    }
}