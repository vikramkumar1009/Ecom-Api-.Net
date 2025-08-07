using Dapper;
using DapperDemoInterface.LoginInterface;
using KrayinModel.Models.Entities;
using System.Data;
using System.Text.Json;
using System.Threading.Tasks;

namespace DapperDemoRepository.LoginRepo
{
    public class LoginRepo : Ilogin
    {
        private readonly IDbConnection _connection;

        public LoginRepo(IDbConnection connection)
        {
            _connection = connection;
        }

        public async Task<LoginResponseDto> Login(string email, string password)
        {
            var parameters = new DynamicParameters();
            parameters.Add("p_email", email);

            if (_connection.State != ConnectionState.Open)
                _connection.Open();

            var resultJson = await _connection.QueryFirstOrDefaultAsync<string>(
                "SELECT fn_user_login(@p_email)", parameters);

            if (string.IsNullOrWhiteSpace(resultJson))
            {
                return new LoginResponseDto
                {
                    status = "fail",
                    message = "Invalid response from server"
                };
            }

            var jsonDoc = JsonDocument.Parse(resultJson).RootElement;

            if (jsonDoc.GetProperty("status").GetString() != "success")
            {
                return new LoginResponseDto
                {
                    status = "fail",
                    message = jsonDoc.GetProperty("message").GetString()
                };
            }

            var hash = jsonDoc.GetProperty("passwordHash").GetString();

            if (!BCrypt.Net.BCrypt.Verify(password, hash))
            {
                return new LoginResponseDto
                {
                    status = "fail",
                    message = "Invalid password"
                };
            }

            return new LoginResponseDto
            {
                status = "success",
                message = "Login successful",
                userId = jsonDoc.GetProperty("id").GetInt32(),
                userName = jsonDoc.GetProperty("name").GetString(),
                userEmail = jsonDoc.GetProperty("email").GetString(),
                userRoleId = jsonDoc.GetProperty("role_id").GetInt32(),
                userRole = jsonDoc.GetProperty("role_name").GetString(),
                token = null // Token generation can be handled elsewhere
            };
        }
    }
}
