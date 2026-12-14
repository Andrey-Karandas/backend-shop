using WebAPI.Models.Entities;

namespace WebAPI.DataAccess.Repository.IRepository
{
    public interface ICustomerRepository
    {
        void AddCustomer(Customer customer);

        Customer? GetCustomerByPhoneNumber(string phoneNumber);

        Customer? GetCustomerByEmail(string email);
    }
}
