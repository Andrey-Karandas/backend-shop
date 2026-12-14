using WebAPI.DataAccess.Repository.IRepository;
using WebAPI.Models.Entities;

namespace WebAPI.DataAccess.Repository
{
    public class RegisterRepository : IRegisterRepository
    {
        private readonly AppDbContext _context;

        public RegisterRepository(AppDbContext context)
        {
            _context = context;
        }

        public void AddCustomer(Customer customer)
        {
            _context.Customers.Add(customer);
            _context.SaveChanges();
        }

        public Customer? GetCustomerByPhoneNumber(string phoneNumber)
        {
            return _context.Customers.FirstOrDefault(c => c.PhoneNumber == phoneNumber);
        }

        public Customer? GetCustomerByEmail(string email)
        {
            return _context.Customers.FirstOrDefault(c => c.Email == email);
        }
    }
}