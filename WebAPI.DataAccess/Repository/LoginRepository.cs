using System.Linq;
using WebAPI.DataAccess.Repository.IRepository;
using WebAPI.Models.Entities;

namespace WebAPI.DataAccess.Repository
{
    public class LoginRepository : ILoginRepository
    {
        private readonly AppDbContext _context;

        public LoginRepository(AppDbContext context)
        {
            _context = context;
        }

        public Customer GetCustomerByEmail(string email)
        {
            return _context.Customers.FirstOrDefault(c => c.Email == email);
        }
    }
}