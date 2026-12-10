using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WebAPI.Models;

namespace WebAPI.Core.IServices
{
    public interface ICustomerService
    {
        bool CreateCustomer(Customer customer);
    }
}
