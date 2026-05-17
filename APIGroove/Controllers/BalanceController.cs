using APIGroove.Interfaces;
using APIGroove.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIGroove.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize] // 👈 обязательно
    public class BalanceController : ControllerBase
    {
        private readonly IBalanceService _balanceService;

        public BalanceController(IBalanceService balanceService)
        {
            _balanceService = balanceService;
        }

        [HttpPost("topup")]
        public async Task<IActionResult> TopUpBalance([FromBody] TopUpBalanceDto dto)
        {
            var userId = User.GetUserId(); // 👈 из JWT

            if (dto.Amount <= 0)
                return BadRequest("Сумма должна быть больше 0");

            var result = await _balanceService.TopUpBalanceAsync(userId, dto.Amount);

            return result
                ? Ok("Баланс успешно пополнен")
                : NotFound("Пользователь не найден");
        }
    }
}
