using Exceptions;
using Validators;
using WebAPI.Core.IServices;
using WebAPI.DataAccess.Repository.IRepository;
using WebAPI.Models.Entities;

namespace WebAPI.Core
{
    public class RegisterService : IRegisterService
    {
        private readonly IRegisterRepository _registerRepository;
        private readonly CustomerValidator _customerValidator;

        public RegisterService(IRegisterRepository registerRepository, CustomerValidator customerValidator)
        {
            _registerRepository = registerRepository;
            _customerValidator = customerValidator;
        }

        public bool CreateCustomer(Customer customer)
        {
            _customerValidator.Validate(customer);

            Customer existingCustomer = _registerRepository.GetCustomerByPhoneNumber(customer.PhoneNumber);
            if(existingCustomer != null && existingCustomer.PhoneNumber == customer.PhoneNumber)
            {
                throw new DuplicateFieldException("PhoneNumber", "Користувач з таким номером телефону вже існує.");
            }

            _registerRepository.AddCustomer(customer);
            return true;
        }
    }
}