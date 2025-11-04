using APIGroove.Interfaces;
using APIGroove.Requests;
using Microsoft.AspNetCore.Mvc;

namespace APIGroove.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConfirmPurchaseController : ControllerBase
    {
        private readonly IConfirmPurchaseService _confpurchaseService;

        public ConfirmPurchaseController(IConfirmPurchaseService confpurchaseService)
        {
            _confpurchaseService = confpurchaseService;
        }

        [HttpPost("confirm")]
        public async Task<IActionResult> Confirm([FromBody] ConfirmPurchaseDto dto)
        {
            var result = await _confpurchaseService.ConfirmPurchaseAsync(dto);
            return result ? Ok("Покупка оформлена") : BadRequest("Не удалось оформить покупку");
        }
    }
}
