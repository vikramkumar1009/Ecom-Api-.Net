using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KrayinModel.Models.Entities
{
    public class LoginResponseDto
    {
        public string status { get; set; }
        public string message { get; set; }
        public int userId { get; set; }
        public string userName { get; set; }
        public string userEmail { get; set; }
        public string userRole { get; set; }
        public int userRoleId { get; set; }
        public string token { get; set; }

    }
}
