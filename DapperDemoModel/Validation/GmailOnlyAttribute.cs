using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DapperDemoModel.Validation
{
    public class GmailOnlyAttribute : ValidationAttribute
    {
        protected override ValidationResult IsValid(object value, ValidationContext validationContext)
        {
            var email = value as string;

            if (!string.IsNullOrEmpty(email) && email.EndsWith("@gmail.com", StringComparison.OrdinalIgnoreCase))
                return ValidationResult.Success;

            return new ValidationResult("Email must be a valid Gmail address.");
        }
    }
}
