using APIGroove.Interfaces;
using APIGroove.Requests;
using Microsoft.AspNetCore.Mvc;

namespace APIGroove.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ScheduleController : ControllerBase
    {
        private readonly IScheduleService _scheduleService;

        public ScheduleController(IScheduleService scheduleService)
        {
            _scheduleService = scheduleService;
        }

        [HttpGet("types")]
        public async Task<ActionResult<List<TypeClassDto>>> GetAllTypes()
        {
            var types = await _scheduleService.GetAllTypeClassesAsync();
            return Ok(types);
        }

        [HttpGet("group-classes")]
        public async Task<ActionResult<List<GroupClassScheduleDto>>> GetSchedule([FromQuery] DateTime date, [FromQuery] int? typeId = null)
        {
            var schedule = await _scheduleService.GetScheduleByDateAsync(date, typeId);
            return Ok(schedule);
        }
    }
}
