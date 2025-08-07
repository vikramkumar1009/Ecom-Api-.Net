using Dapper;
using DapperDemoInterface.CartInterface;
using DapperDemoModel.Model;
using DocumentFormat.OpenXml.Office2010.Excel;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace DapperDemoRepository.CarRepo
{
   
    public class CartRepo : ICart
    {
        private readonly IDbConnection _connection;

        public CartRepo(IDbConnection connection )
        {
            _connection = connection;
        }
        public async Task<CartItem> addCart(CartItem cartItem)
        {

            var datajson = JsonSerializer.Serialize(cartItem,new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            });
            var parameters = new DynamicParameters();
            parameters.Add("@p_cart", datajson);
            if (_connection.State != ConnectionState.Open)
             _connection.Open();
            var query = "CALL sp_add_to_cart_json(@p_cart::json);";
            await _connection.ExecuteAsync(query, parameters);
            return cartItem;

        }


        public async Task<bool> deleteCart(int cartId, int? userId)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_product_id", cartId);
            parameters.Add("@p_user_id", userId ?? 0); // Treat NULL as 0 (guest)

            await _connection.ExecuteAsync("CALL sp_delete_cart_item(@p_product_id,@p_user_id);", parameters);
            return true;
        }

        public async Task<string> getCart(int? userId )
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_user_id", userId ?? 0);

            if (_connection.State != ConnectionState.Open)
                _connection.Open();
            var query = "SELECT public.fn_get_cart_with_total(@p_user_id);";
            var result = await _connection.QueryFirstOrDefaultAsync<string>(query, parameters);
            return result;
        }

        public async Task<string> getallCart()
        {
            if (_connection.State != ConnectionState.Open)
                _connection.Open();

            var query = "SELECT public.sp_get_all_cart_items_json();";
            var result = await _connection.QueryFirstOrDefaultAsync<string>(query);
            return result;
        }

        public async Task<CartItem> UpdateCart(CartItem cartItem, int id)
        {
            var cartDict = new Dictionary<string, object?>
            {
                ["cartId"] = id,
                ["quantity"] = cartItem.Quantity
            };

            if (cartItem.UserId > 0)
                cartDict["userId"] = cartItem.UserId;

            var datajson = JsonSerializer.Serialize(cartDict, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            var parameters = new DynamicParameters();
            parameters.Add("@p_cart_item", datajson);

            if (_connection.State != ConnectionState.Open)
                _connection.Open();

            var query = "CALL sp_update_cart_item_json(@p_cart_item::json);";
            await _connection.ExecuteAsync(query, parameters);

            return cartItem;
        }



    }
}
