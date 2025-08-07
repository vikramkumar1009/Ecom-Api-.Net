using DapperDemoModel.Model.ExcelImport;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace DapperDemoInterface.ExcelImport
{
    public interface IexcelImport
    {
        
        Task ImportAsync(IEnumerable<Employee> employees);



        Task updateEmployeeAsync(Employee employee,int id);


        Task<string> GetAllEmployeesAsync(); 


        Task<string> GetEmployeeByIdAsync(int id);


        Task DeleteEmployeeAsync(int id);


        Task<string> GetExportDataAsync(); 
    }
}