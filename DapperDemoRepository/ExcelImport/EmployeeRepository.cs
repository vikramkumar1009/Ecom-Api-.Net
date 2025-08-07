using Dapper;
using DapperDemoInterface.ExcelImport;
using DapperDemoModel.Model.ExcelImport;
using System.Collections.Generic;
using System.Data;
using System.Text.Json;
using System.Threading.Tasks;
  
namespace DapperDemoRepository.ExcelImport
{
    public class EmployeeRepository : IexcelImport
    {
        private readonly IDbConnection _dbConnection;

        public EmployeeRepository(IDbConnection dbConnection)
        {
            _dbConnection = dbConnection;
        }

    
        public async Task ImportAsync(IEnumerable<Employee> employees)
        {
            var dataJson = JsonSerializer.Serialize(employees, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            var parameters = new DynamicParameters();
            parameters.Add("@in_payload", dataJson);

            await _dbConnection.ExecuteAsync("CALL usp_import_employee_json(@in_payload::json)", parameters);
        }


        public async Task updateEmployeeAsync(Employee employee, int id)
        {
            var employeeWithId = new Dictionary<string, object>
            {
                ["id"] = id,
            };

            if (!string.IsNullOrWhiteSpace(employee.FullName))
                employeeWithId["fullName"] = employee.FullName;

            if (!string.IsNullOrWhiteSpace(employee.Email))
                employeeWithId["email"] = employee.Email;

            if (!string.IsNullOrWhiteSpace(employee.Department))
                employeeWithId["department"] = employee.Department;

            if (employee.HireDate != default)
                employeeWithId["hireDate"] = employee.HireDate.ToString("yyyy-MM-dd");

            var json = JsonSerializer.Serialize(employeeWithId, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            var parameters = new DynamicParameters();
            parameters.Add("@in_payload", json);

            await _dbConnection.ExecuteAsync("CALL usp_update_employee_json(@in_payload::jsonb)", parameters);
        }



        public async Task<string> GetEmployeeByIdAsync(int id)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@id", id);

            var result = await _dbConnection.QueryFirstOrDefaultAsync<string>(
                "SELECT public.fn_getEmpbyid(@id)", parameters);

            return result ?? "{}";
        }


        public async Task<string> GetAllEmployeesAsync()
        {
            var result = await _dbConnection.QueryFirstOrDefaultAsync<string>(
                "SELECT public.fn_get_all_employees()");

            return result ?? "[]";
        }


        public async Task DeleteEmployeeAsync(int id)
        {
            var json = JsonSerializer.Serialize(new { id });

            var parameters = new DynamicParameters();
            parameters.Add("@in_payload", json);

            await _dbConnection.ExecuteAsync("CALL usp_delete_employee_json(@in_payload::json)", parameters);
        }


        public async Task<string> GetExportDataAsync()
        {

            var result = await _dbConnection.QueryFirstOrDefaultAsync<string>(
                "SELECT fn_get_employees_export_json()");

            return result ?? "[]";
        }
    }
}