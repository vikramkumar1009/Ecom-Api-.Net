using System.ComponentModel.DataAnnotations;
using System.Text.RegularExpressions;

namespace DapperDemoModel.Validation
{
    public class PasswordMatchAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var password = value as string;

            if (string.IsNullOrWhiteSpace(password))
            {
                return new ValidationResult("Password is required.");
            }


            var pattern = @"^(?=.*[a-z])(?=.*[A-Z])(?=.*\d)(?=.*[^a-zA-Z0-9]).{6,}$";

            if (!Regex.IsMatch(password, pattern))
            {
                return new ValidationResult("Password must contain at least 1 uppercase, 1 lowercase, 1 digit, 1 special character, and be at least 6 characters long.");
            }

            return ValidationResult.Success;
        }
    }
}
