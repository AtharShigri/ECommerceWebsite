using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using NorthBliss.API.Services.Interfaces;
using NorthBliss.API.DTOs;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace NorthBliss.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        // GET /api/cart
        [HttpGet]
        public async Task<IActionResult> GetCart()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier); // use built-in type

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var cartItems = await _cartService.GetCartItemsAsync(userId);
            return Ok(cartItems);
        }

        // POST /api/cart/add
        [HttpPost("add")]
        public async Task<IActionResult> AddToCart([FromBody] CartAddRequestDTO request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _cartService.AddToCartAsync(userId, request.ProductId, request.Quantity);
            if (!result) return BadRequest("Failed to add to cart");

            return Ok(new { message = "Item added to cart" });
        }

        [HttpPut("update-quantity")]
        public async Task<IActionResult> UpdateQuantity([FromBody] UpdateQuantityDTO request)
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(userId)) return Unauthorized();

            var result = await _cartService.UpdateQuantityAsync(userId, request.ProductId, request.Quantity);
            if (!result) return BadRequest("Failed to update quantity");

            return Ok(new { message = "Quantity updated successfully" });
        }

        // DELETE /api/cart/{itemId}
        [HttpDelete("{itemId}")]
        public async Task<IActionResult> RemoveItem(int itemId)
        {
            var result = await _cartService.RemoveCartItemAsync(itemId);
            if (!result) return NotFound("Item not found");

            return Ok(new { message = "Item removed from cart" });
        }

        // DELETE /api/cart/clear
        [HttpDelete("clear")]
        public async Task<IActionResult> ClearCart()
        {
            var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(userId))
                return Unauthorized();

            var result = await _cartService.ClearCartAsync(userId);
            return Ok(new { message = "Cart cleared" });
        }
    }
}
