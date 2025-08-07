using DapperDemoInterface.CartInterface;
using DapperDemoModel.Model;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace DapperDemoApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICart _cart;

        public CartController(ICart cart)
        {
            _cart = cart;
        }
        [HttpPost("add")]
        public async Task<IActionResult> AddCart([FromBody] CartItem cartItem)
        {
            var result = await _cart.addCart(cartItem);
            return Ok(result);
        }
        [HttpPut("update/")]
        public async Task<IActionResult> UpdateCart([FromBody] CartItem cartItem, [FromQuery] int id)
        {
            var result = await _cart.UpdateCart(cartItem,id);
            return Ok(result);
        }
        [HttpGet("get")]
        public async Task<IActionResult> GetCart(int? userId)
        {
            var result = await _cart.getCart(userId);
            return Ok(result);
        }

        [HttpGet("getcarts")]
        public async Task<IActionResult> GetallCart()
        {
            var result = await _cart.getallCart();
            return Ok(result);
        }
        [HttpDelete("delete/{cartId}")]
        public async Task<IActionResult> DeleteCart(int cartId, int? userId)
        {
            var result = await _cart.deleteCart(cartId, userId);
            return Ok(result);
        }
    }
}
