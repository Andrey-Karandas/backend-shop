using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using WebAPI.Models.Entities;
using Exceptions;

namespace Validators
{
    public class CustomerValidator
    {
        private const int MaxNameLength = 32;
        private const int MinPasswordLength = 8;

        private static readonly Regex PhoneRegex = new(@"^\+380\d{9}$", RegexOptions.Compiled);
        private static readonly Regex EmailRegex = new(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);

        public void Validate(Customer customer)
        {
            var errors = new Dictionary<string, string>();

            ValidateRequiredName(errors, nameof(Customer.FirstName), customer.FirstName);
            ValidateRequiredName(errors, nameof(Customer.LastName), customer.LastName);

            if (!string.IsNullOrWhiteSpace(customer.MiddleName) && customer.MiddleName.Length > MaxNameLength)
            {
                errors[nameof(Customer.MiddleName)] = $"Поле по бітькові не повинно перевищувати {MaxNameLength} символів.";
            }

            if (string.IsNullOrWhiteSpace(customer.PhoneNumber))
            {
                errors[nameof(Customer.PhoneNumber)] = "Номер телефону є обов'язковим.";
            }
            else if (!PhoneRegex.IsMatch(customer.PhoneNumber))
            {
                errors[nameof(Customer.PhoneNumber)] = "Номер телефону має неправильний формат. Очікується +380XXXXXXXXX.";
            }

            if (string.IsNullOrWhiteSpace(customer.Email))
            {
                errors[nameof(Customer.Email)] = "Email є обов'язковим.";
            }
            else if (!EmailRegex.IsMatch(customer.Email))
            {
                errors[nameof(Customer.Email)] = "Email має неправильний формат.";
            }

            if (string.IsNullOrWhiteSpace(customer.Password))
            {
                errors[nameof(Customer.Password)] = "Пароль є обов'язковим.";
            }
            else if (customer.Password.Length < MinPasswordLength)
            {
                errors[nameof(Customer.Password)] = $"Пароль повинен містити щонайменше {MinPasswordLength} символів.";
            }

            if (errors.Count > 0)
            {
                throw new ValidationException(errors);
            }
        }

        private static void ValidateRequiredName(Dictionary<string, string> errors, string fieldName, string? value)
        {
            var ukrainianFieldName = fieldName switch
            {
                nameof(Customer.FirstName) => "Ім'я",
                nameof(Customer.LastName) => "Прізвище",
                _ => fieldName
            };

            if (string.IsNullOrWhiteSpace(value))
            {
                errors[fieldName] = $"{ukrainianFieldName} є обов'язковим.";
            }
            else if (value.Length > MaxNameLength)
            {
                errors[fieldName] = $"{ukrainianFieldName} не повинно перевищувати {MaxNameLength} символів.";
            }
        }
    }
}