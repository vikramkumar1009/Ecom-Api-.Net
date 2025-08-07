using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DapperDemoModel.Model
{
    public class UserUpdateDto
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Contact { get; set; }
        public string? Image { get; set; }
        public string? Address { get; set; }
        public int? Role { get; set; }
        public string? Password { get; set; }
    }
}
