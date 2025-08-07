using DapperDemoModel.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DapperDemoInterface.UserInterface
{
    public interface Iuser
    {
        Task<User> addUser(byte[]  filedata,string filename ,User user);
        Task<UserUpdateDto>  updateUser(byte[] filedata, string filename , UserUpdateDto userDto, int id);
        Task<string>  getallUser();
        Task<string>  getUserbyid(int id);
        Task<bool>  DeleteUser(int id);

        
    }
}
