using Dapper;
using DapperDemoInterface.Product;
using DapperDemoModel.Model;
using System.Data;
using System.Text.Json;

namespace DapperDemoRepository.ProductRepo
{
    public class ProductRepo : Iproduct
    {
        private readonly IDbConnection _connection;

        public ProductRepo(IDbConnection connection)
        {
            _connection = connection;
        }

        public async Task<Products> addProduct(byte[] imagedata, string imagename, Products products)
        {
            // Save image to wwwroot/uploads
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "productimage");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}_{imagename}";
            var fullPath = Path.Combine(uploadsFolder, uniqueFileName);
            var fileUrlPath = Path.Combine("productimage", uniqueFileName).Replace("\\", "/");

            await File.WriteAllBytesAsync(fullPath, imagedata);

            // Add image path to product
            products.productImage = fileUrlPath;

            var json = JsonSerializer.Serialize(products, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            var parameters = new DynamicParameters();
            parameters.Add("@p_action", "insert");
            parameters.Add("@p_data", json);

            try
            {
                if (_connection.State != ConnectionState.Open)
                    _connection.Open();

                await _connection.ExecuteAsync("CALL sp_manage_product(@p_action, @p_data::json)", parameters);
            }
            catch (Exception ex)
            {
                throw new Exception("Error while adding product", ex);
            }

            return products;
        }

        public async Task<Products> updateProduct(byte[] imagedata, string imagename, Products products, int id)
        {
            // Save image
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "productimage");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = $"{Guid.NewGuid()}_{imagename}";
            var fullPath = Path.Combine(uploadsFolder, uniqueFileName);
            var fileUrlPath = Path.Combine("productimage", uniqueFileName).Replace("\\", "/");

            await File.WriteAllBytesAsync(fullPath, imagedata);

            var productDict = new Dictionary<string, object?>
            {
                ["productId"] = id
            };

            if (!string.IsNullOrWhiteSpace(products.productName))
                productDict["productName"] = products.productName;

            if (!string.IsNullOrWhiteSpace(products.productDescription))
                productDict["productDescription"] = products.productDescription;

            if (products.productPrice > 0)
                productDict["productPrice"] = products.productPrice;

            if (products.productQuantity > 0)
                productDict["productQuantity"] = products.productQuantity;

            if (!string.IsNullOrWhiteSpace(fileUrlPath))
                productDict["productImage"] = fileUrlPath;

            if (products.categoryId > 0)
                productDict["categoryId"] = products.categoryId;

            var json = JsonSerializer.Serialize(productDict, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            var parameters = new DynamicParameters();
            parameters.Add("@p_action", "update");
            parameters.Add("@p_data", json);

            try
            {
                if (_connection.State != ConnectionState.Open)
                    _connection.Open();

                await _connection.ExecuteAsync("CALL sp_manage_product(@p_action, @p_data::json)", parameters);
            }
            catch (Exception ex)
            {
                throw new Exception("Error while updating product", ex);
            }

            return products;
        }

        public async Task<bool> deleteProduct(int id)
        {
            var json = JsonSerializer.Serialize(new { productId = id }, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            var parameters = new DynamicParameters();
            parameters.Add("@p_action", "delete");
            parameters.Add("@p_data", json);

            try
            {
                if (_connection.State != ConnectionState.Open)
                    _connection.Open();

                await _connection.ExecuteAsync("CALL sp_manage_product(@p_action, @p_data::json)", parameters);
            }
            catch (Exception ex)
            {
                throw new Exception("Error while deleting product", ex);
            }

            return true;
        }

        public async Task<string> getProduct()
        {
            const string query = "SELECT fn_get_all_products()";
            if (_connection.State != ConnectionState.Open)
                _connection.Open();

            var result = await _connection.ExecuteScalarAsync<string>(query);
            return result ?? "[]";
        }

        public async Task<string> getProductbyid(int id)
        {
            var parameters = new DynamicParameters();
            parameters.Add("@p_id", id);

            const string query = "SELECT fn_get_product_by_id(@p_id)";
            if (_connection.State != ConnectionState.Open)
                _connection.Open();

            var result = await _connection.ExecuteScalarAsync<string>(query, parameters);
            return result ?? "{}";
        }
    }
}
