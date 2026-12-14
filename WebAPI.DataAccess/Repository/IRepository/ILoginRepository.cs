using WebAPI.Models.Entities;

namespace WebAPI.DataAccess.Repository.IRepository
{
    public interface ILoginRepository
    {
        Customer GetCustomerByEmail(string email);
    }
}