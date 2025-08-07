using KrayinModel.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DapperDemoInterface.LoginInterface
{
    public interface Ilogin
    {
        Task<LoginResponseDto> Login(string username, string password);

    }
}
