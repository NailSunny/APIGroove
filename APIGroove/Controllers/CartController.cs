using APIGroove.Interfaces;
using APIGroove.Requests;
using Microsoft.AspNetCore.Mvc;

namespace APIGroove.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CartController : ControllerBase
    {
        private readonly ICartService _cartService;

        public CartController(ICartService cartService)
        {
            _cartService = cartService;
        }

        [HttpPost("add")]
        public async Task<IActionResult> Add([FromBody] AddToCartDto dto)
        {
            var result = await _cartService.AddToCartAsync(dto);
            return result ? Ok("Добавлено") : BadRequest("Ошибка при добавлении");
        }

        [HttpPost("remove")]
        public async Task<IActionResult> Remove([FromBody] AddToCartDto dto)
        {
            var result = await _cartService.RemoveFromCartAsync(dto);
            return result ? Ok("Удалено") : NotFound("Не найдено");
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetCart(int userId)
        {
            var cart = await _cartService.GetCartAsync(userId);
            return cart != null ? Ok(cart) : NotFound("Пользователь не найден");
        }
    }
}
