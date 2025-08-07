using DapperDemoApi.Modeldto;
using DapperDemoInterface.Product;
using DapperDemoModel.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.IO;

namespace DapperDemoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly Iproduct _iproduct;

        public ProductController(Iproduct iproduct)
        {
            _iproduct = iproduct;
        }

        [Authorize(Roles = "Admin")]
        [HttpPost("add_product")]
 
        public async Task<IActionResult> AddProduct([FromForm] ProductDto productDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            if (productDto.productImage == null || productDto.productImage.Length == 0)
                return BadRequest("Image file is required.");

            if (!productDto.productImage.ContentType.StartsWith("image/"))
                return BadRequest("Only image files are allowed.");

            // Extract image data and name
            byte[] imageData;
            string imageName;

            using (var ms = new MemoryStream())
            {
                await productDto.productImage.CopyToAsync(ms);
                imageData = ms.ToArray();
                imageName = productDto.productImage.FileName;
            }

            // Map DTO to model
            var product = new Products
            {
                productName = productDto.productName,
                productDescription = productDto.productDescription,
                productPrice = productDto.productPrice,
                productQuantity = productDto.productQuantity,
                categoryId = productDto.categoryId
            };

            // Save using repository
            var result = await _iproduct.addProduct(imageData, imageName, product);

            return Ok(new
            {
                message = "Product added successfully",
                product = result
            });
        }


        [Authorize(Roles = "Admin")]
        [HttpPut("update_product")]
        public async Task<IActionResult> UpdateProduct([FromForm] ProductDto productDto, [FromQuery] int id)
        {
            byte[] imageData = null;
            string imageName = null;

            if (productDto.productImage != null)
            {
                using (var ms = new MemoryStream())
                {
                    await productDto.productImage.CopyToAsync(ms);
                    imageData = ms.ToArray();
                    imageName = productDto.productImage.FileName;
                }
            }

            var product = new Products
            {
                productName = productDto.productName,
                productDescription = productDto.productDescription,
                productPrice = productDto.productPrice,
                productQuantity = productDto.productQuantity,
                categoryId = productDto.categoryId
            };

            await _iproduct.updateProduct(imageData, imageName, product, id);
            return Ok("Product updated successfully");
        }

        [Authorize(Roles = "Admin,Seller")]
        [HttpDelete("delete_product/{id:int}")]
        public async Task<IActionResult> DeleteProduct(int id)
        {
            await _iproduct.deleteProduct(id);
            return Ok("Product deleted successfully");
        }

        [HttpGet("get_product")]
        public async Task<IActionResult> GetProduct()
        {
            var result = await _iproduct.getProduct();
            return Ok(result);
        }

        [Authorize(Roles = "Admin,Seller,Customer")]
        [HttpGet("get_product_by_id/{id:int}")]
        public async Task<IActionResult> GetProductById(int id)
        {
            var result = await _iproduct.getProductbyid(id);
            return Ok(result);
        }
    }
}
