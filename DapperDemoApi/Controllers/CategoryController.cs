using DapperDemoInterface.Categories;
using DapperDemoModel.Model;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DapperDemoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly Icategory _icategory;

        public CategoryController(Icategory icategory)
        {
            _icategory = icategory;
        }

        [Authorize(Roles = "Admin,Seller")]

        [HttpPost("addCategory")]
        public async Task<IActionResult> AddCategory([FromBody] Category category)
        {
            if (category == null)
            {
                return BadRequest("Category cannot be null");
            }


            await _icategory.addCategory(category);
            return Ok("Category Added");
        }
        [Authorize(Roles = "Admin,Seller")]
        [HttpPut("updateCategory")]
        public async Task<IActionResult> UpdateCategory([FromBody] Category category,int id)
        {
            if (category == null)
            {
                return BadRequest("Category cannot be null");
            }

            await _icategory.updateCategory(category,id);
            return Ok("Category Updated");
        }
        [Authorize(Roles = "Admin,Seller,Customer")]
        [HttpGet("getallCategory")]
        public async Task<IActionResult> GetAllCategory()
        {
            var result = await _icategory.getallCategory();
            return Ok(result);
        }
        [Authorize(Roles = "Admin,Seller,Customer")]
        [HttpGet("getCategorybyid/{id}")]
        public async Task<IActionResult> GetCategoryById(int id)
        {
            var result = await _icategory.getCategorybyid(id);
            if (result == null)
            {
                return NotFound("Category not found");
            }
            return Ok(result);
        }
        [Authorize(Roles = "Admin,Seller")]
        [HttpDelete("deleteCategory/{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var result = await _icategory.deleteCategory(id);
            if (!result)
            {
                return NotFound("Category not found");
            }
            return Ok("Category Deleted");

        }
    }
}
