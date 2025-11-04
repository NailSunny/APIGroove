using APIGroove.Interfaces;
using APIGroove.Service;
using Microsoft.AspNetCore.Mvc;

namespace APIGroove.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegistryController : ControllerBase
    {
        private readonly IRegistryService _service;

        public RegistryController(IRegistryService service)
        {
            _service = service;
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetAll(int userId)
        {
            var result = await _service.GetUserRegistryAsync(userId);
            return Ok(result);
        }

        [HttpGet("{userId}/date-range")]
        public async Task<IActionResult> GetByDateRange(int userId, [FromQuery] DateTime from, [FromQuery] DateTime to)
        {
            var result = await _service.GetUserRegistryForPeriodAsync(userId, from, to);
            return Ok(result);
        }


        [HttpDelete("{registryId}/cancel")]
        public async Task<IActionResult> CancelRegistry(int registryId, [FromQuery] int userId)
        {
            var success = await _service.CancelRegistryAsync(registryId, userId);
            if (!success) return BadRequest("Нельзя отменить занятие (меньше 24 часов или не существует).");
            return Ok("Запись успешно отменена.");
        }
    }
}
