using APIGroove;
using APIGroove.Interfaces;
using APIGroove.Requests;
using Microsoft.AspNetCore.Authorization;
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

        [Authorize(Roles = "Trainer,Admin")]
        [HttpGet("trainer/{trainerId}/group")]
        public async Task<ActionResult<List<TrainerGroupLessonDto>>> GetTrainerGroupSchedule(int trainerId, [FromQuery] DateTime date)
        {
            if (!await CanAccessTrainerScheduleAsync(trainerId))
                return Forbid();

            var schedule = await _scheduleService.GetTrainerGroupScheduleAsync(trainerId, date);
            return Ok(schedule);
        }

        [Authorize(Roles = "Trainer,Admin")]
        [HttpGet("trainer/{trainerId}/personal")]
        public async Task<ActionResult<List<TrainerPersonalLessonDto>>> GetTrainerPersonalSchedule(int trainerId, [FromQuery] DateTime date)
        {
            if (!await CanAccessTrainerScheduleAsync(trainerId))
                return Forbid();

            var schedule = await _scheduleService.GetTrainerPersonalScheduleAsync(trainerId, date);
            return Ok(schedule);
        }

        private async Task<bool> CanAccessTrainerScheduleAsync(int trainerId)
        {
            if (User.IsInRole("Admin")) return true;
            if (!User.IsInRole("Trainer")) return false;

            return await _scheduleService.TrainerBelongsToUserAsync(trainerId, User.GetUserId());
        }
    }
}
