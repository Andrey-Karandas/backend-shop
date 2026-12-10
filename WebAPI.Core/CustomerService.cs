using Exceptions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Validators;
using WebAPI.Core.IServices;
using WebAPI.DataAccess.Repository;
using WebAPI.DataAccess.Repository.IRepository;
using WebAPI.Models;

namespace WebAPI.Core
{
    public class CustomerService : ICustomerService
    {
        private readonly ICustomerRepository _customerRepository;
        private readonly CustomerValidator _customerValidator;

        public CustomerService(ICustomerRepository customerRepository, CustomerValidator customerValidator)
        {
            _customerRepository = customerRepository;
            _customerValidator = customerValidator;
        }
        public bool CreateCustomer(Customer customer)
        {
            _customerValidator.Validate(customer);

            Customer existingCustomer = _customerRepository.GetCustomerByPhoneNumber(customer.PhoneNumber);
            if(existingCustomer != null && existingCustomer.PhoneNumber == customer.PhoneNumber)
            {
                throw new DuplicateFieldException("PhoneNumber", "Користувач з таким номером телефону вже існує.");
            }

            _customerRepository.AddCustomer(customer);
            return true;
        }
    }
}
