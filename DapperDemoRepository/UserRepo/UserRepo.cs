using Dapper;
using DapperDemoInterface.UserInterface;
using DapperDemoModel.Model;
using DocumentFormat.OpenXml.Spreadsheet;
using DocumentFormat.OpenXml.Wordprocessing;
using NpgsqlTypes;
using System.Data;
using System.Text.Json;

namespace DapperDemoRepository.UserRepo
{
    public class UserRepo : Iuser
    {
        private readonly IDbConnection _connection;

        public UserRepo(IDbConnection connection)
        {
            _connection = connection;
        }

        public async Task<User> addUser(byte[] filedata, string filename, User user)
        {
            if (!string.IsNullOrWhiteSpace(user.Password))
            {
                user.Password = BCrypt.Net.BCrypt.HashPassword(user.Password);
            }

        
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}_{filename}";
            var fullFilePath = Path.Combine(uploadsFolder, uniqueFileName);
            var fileUrlPath = Path.Combine("uploads", uniqueFileName).Replace("\\", "/");

            await File.WriteAllBytesAsync(fullFilePath, filedata);


            user.Image = fileUrlPath;

    
            var userJson = JsonSerializer.Serialize(user, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            var parameters = new DynamicParameters();
            parameters.Add("@p_json", userJson);

            try
            {
                if (_connection.State != ConnectionState.Open)
                    _connection.Open();

                await _connection.ExecuteAsync("CALL sp_add_user(@p_json::json)", parameters);
            }
            catch (Exception ex)
            {
                throw new Exception("An error occurred while adding the user.", ex);
            }
            finally
            {
                if (_connection.State == ConnectionState.Open)
                    _connection.Close();
            }

            return user;
        }




        public async Task<bool> DeleteUser(int id)
        {
            var parameters = new DynamicParameters();
            parameters.Add("p_id", id);
            if (_connection.State != ConnectionState.Open)
                _connection.Open();
            await _connection.ExecuteAsync("CALL sp_delete_user(@p_id)", parameters);
            return true;
        }

        public async Task<string> getallUser()
        {



            if (_connection.State != ConnectionState.Open)
                _connection.Open();

            const string query = "SELECT public.fn_getall_user();";
            var result = await _connection.QuerySingleOrDefaultAsync<string>(query);

            return result ?? "[]";



        }

        public async Task<string> getUserbyid(int id)
        {
            if (_connection.State != ConnectionState.Open)
                _connection.Open();

            const string query = "SELECT public.fn_getuser_id(@p_id);";
            var parameters = new DynamicParameters();
            parameters.Add("p_id", id, DbType.Int32);

            var result = await _connection.QuerySingleOrDefaultAsync<string>(query, parameters);
            return result ?? "{}";

        }


        public async Task<UserUpdateDto> updateUser(byte[] filedata, string filename, UserUpdateDto userDto, int id)
        {
            if (!string.IsNullOrWhiteSpace(userDto.Password))
            {
                userDto.Password = BCrypt.Net.BCrypt.HashPassword(userDto.Password);
            }


            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}_{filename}";
            var fullFilePath = Path.Combine(uploadsFolder, uniqueFileName);
            var fileUrlPath = Path.Combine("uploads", uniqueFileName).Replace("\\", "/");

            await File.WriteAllBytesAsync(fullFilePath, filedata);


            userDto.Image = fileUrlPath;

            var userDict = new Dictionary<string, object?>
            {
                ["id"] = id
            };

            if (userDto.Name != null) userDict["name"] = userDto.Name;
            if (userDto.Email != null) userDict["email"] = userDto.Email;
            if (userDto.Contact != null) userDict["contact"] = userDto.Contact;
            if (userDto.Password != null) userDict["password"] = userDto.Password;
            if (userDto.Address != null) userDict["address"] = userDto.Address;
            if (userDto.Role != null) userDict["role"] = userDto.Role;
            if (userDto.Image != null) userDict["image"] = userDto.Image;

            var json = JsonSerializer.Serialize(userDict, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            var parameters = new DynamicParameters();
            parameters.Add("@p_json", json);

            if (_connection.State != ConnectionState.Open)
                _connection.Open();

            await _connection.ExecuteAsync("CALL sp_update_user(@p_json::json)", parameters);

            return userDto;
        }


    }
}
