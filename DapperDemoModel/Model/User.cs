using DapperDemoModel.Validation;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace DapperDemoModel.Model
{
    public class User
    {


        [Required]
        public string Name { get; set; }

        [Required]
        [GmailOnly]
        public string Email { get; set; }

        [Required]
        public string Contact { get; set; }

      
        public string? Image { get; set; }
        public string? Address { get; set; }

        [Required]
        public int Role { get; set; }

        [Required]
        [PasswordMatch]
        public string Password { get; set; }
    }
}
