using Dapper;
using DapperDemoInterface.Categories;
using DapperDemoModel.Model;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DapperDemoRepository.CategoryRepo
{
    public class CatRepo : Icategory
    {
        private readonly IDbConnection _connection;

        public CatRepo(IDbConnection connection)
        {
            _connection = connection;
        }
        public async Task<Category> addCategory(Category category)
        {
            var datajson = JsonSerializer.Serialize(category, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });
            var parameters = new DynamicParameters();
            parameters.Add("p_data", datajson);
            parameters.Add("p_action", "insert", DbType.String);

            if (_connection.State != ConnectionState.Open)
                _connection.Open();
          await  _connection.ExecuteAsync("CALL sp_manage_category(@p_action,@p_data::json)", parameters);
            return category;
        }

        public async Task<bool> deleteCategory(int id)
        {
            var datajson = JsonSerializer.Serialize(new { catId = id }, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            var parameters = new DynamicParameters();
            parameters.Add("@p_Data",datajson );
            parameters.Add("@p_action", "delete", DbType.String);
            if (_connection.State != ConnectionState.Open)
                _connection.Open();
            await _connection.ExecuteAsync("CALL sp_manage_category(@p_action,@p_data::json)", parameters);
            return true;
        }

        public async Task<string> getallCategory()
        {
           
            if(_connection.State != ConnectionState.Open)
                _connection.Open();
           var result = await _connection.QuerySingleOrDefaultAsync<string>("select fn_get_all_categories()");
            return result ?? "[]";

        }

        public async Task<string> getCategorybyid(int id)
        {
    
            var parameters = new DynamicParameters();
            parameters.Add("@p_cat_id", id);
            
            if (_connection.State != ConnectionState.Open)
                _connection.Open();
            var result = await _connection.ExecuteScalarAsync<string>("select fn_get_category_by_id(@p_cat_id);", parameters);
            return (result??"{}");
        }

        public async Task<Category> updateCategory(Category category,int id)
        {
            var categorydb = new
            {
                catId = id,
                category.catName
            };
            var datajson = JsonSerializer.Serialize(categorydb, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });
            var parameters = new DynamicParameters();
            parameters.Add("@p_data", datajson);
            parameters.Add("@p_action", "update", DbType.String);
            if (_connection.State != ConnectionState.Open)
                _connection.Open();
           await _connection.ExecuteAsync("CALL sp_manage_category(@p_action,@p_data::json)", parameters);
            return category;
        }
    }
}
