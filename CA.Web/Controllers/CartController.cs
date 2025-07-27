using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using CA.Application.IServices;

using CA.Application.DTOs;






namespace CA.Web.Controllers
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        [HttpGet]
        public IActionResult Get()
        {
            var userIdClaim = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);
            var cart = _cartService.DisplayCart(userIdClaim);
            return Ok(cart);
        }

        [HttpGet("GetCart")]
        public IActionResult GetCart() {

            var cart = _cartService.AllCarts().Select(u => new CartViewDTO {
                 Quantity = u.Quantity,
                 BookName = u.Book.Name,
                 BookPrice = u.Book.Price
            });
            return Ok(cart);
        }

        [HttpPost("AddToCart")]
        public IActionResult AddToCart(CartDTO cart)
        {
            var userIdClaim = Guid.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value);

            var add = _cartService.AddBookToCart(cart, userIdClaim);
            return Ok(add);
        }
    }
}
