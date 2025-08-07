using DapperDemoModel.Validation;
using System.ComponentModel.DataAnnotations;

namespace DapperDemoApi.Modeldto
{
    public class Userdto
    {
        public string? Name { get; set; }
        public string? Email { get; set; }
        public string? Contact { get; set; }
        public IFormFile? Image { get; set; }
        public string? Address { get; set; }
        public int Role { get; set; }
        public string? Password { get; set; }
    }
}
