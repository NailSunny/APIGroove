using APIGroove.Interfaces;
using APIGroove.Requests;
using Microsoft.AspNetCore.Mvc;

namespace APIGroove.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ArendaController : ControllerBase
    {
        private readonly IArendaService _service;

        public ArendaController(IArendaService service)
        {
            _service = service;
        }

        [HttpGet("free-hours")]
        public async Task<ActionResult<List<FreeHourDto>>> GetFreeHours([FromQuery] DateTime date)
        {
            return Ok(await _service.GetAvailableHoursAsync(date));
        }

        [HttpPost("rent")]
        public async Task<ActionResult> RentHall([FromBody] ArendaRequestDto dto)
        {
            var id = await _service.RentHallAsync(dto);
            return Ok(new { Message = "Аренда успешно оформлена", Id = id });
        }
    }
}
