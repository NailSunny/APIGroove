using APIGroove.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace APIGroove.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ArendaListController : ControllerBase
    {
        private readonly IArendaListService _arendalistService;

        public ArendaListController(IArendaListService arendalistService)
        {
            _arendalistService = arendalistService;
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetUserArendas(int userId)
        {
            var result = await _arendalistService.GetUserArendasAsync(userId);
            return Ok(result);
        }

        [HttpGet("{userId}/filter")]
        public async Task<IActionResult> GetUserArendasByWeek(int userId, [FromQuery] DateTime weekStart, [FromQuery] DateTime weekEnd)
        {
            var result = await _arendalistService.GetUserArendasByWeekAsync(userId, weekStart, weekEnd);
            return Ok(result);
        }

        [HttpDelete("{arendaId}/cancel")]
        public async Task<IActionResult> CancelArenda(int arendaId, [FromQuery] int userId)
        {
            var result = await _arendalistService.CancelArendaAsync(arendaId, userId);
            if (!result) return BadRequest("Аренду невозможно отменить (возможно осталось меньше 24 часов).");
            return Ok("Аренда успешно отменена и средства возвращены.");
        }
    }

}
