using APIGroove.Interfaces;
using APIGroove.Requests;
using Microsoft.AspNetCore.Mvc;

namespace APIGroove.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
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
            var result = await _balanceService.TopUpBalanceAsync(dto.UserId, dto.Amount);
            return result ? Ok("Баланс успешно пополнен") : NotFound("Пользователь не найден");
        }
    }
}
