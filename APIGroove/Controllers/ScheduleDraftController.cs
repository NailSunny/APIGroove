using APIGroove;
using APIGroove.Interfaces;
using APIGroove.Model;
using APIGroove.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIGroove.Controllers
{
    [ApiController]
    [Route("api/schedule")]
    [Authorize(Roles = "Trainer,Admin")]
    public class ScheduleDraftController : ControllerBase
    {
        private readonly IScheduleDraftService _draftService;

        public ScheduleDraftController(IScheduleDraftService draftService)
        {
            _draftService = draftService;
        }

        [HttpGet("trainer/{trainerId}/slots")]
        public async Task<ActionResult<WeekSlotTemplateDto>> GetSlotTemplate(int trainerId, [FromQuery] DateTime weekStart)
        {
            if (!await CanAccessTrainerAsync(trainerId)) return Forbid();
            var monday = ScheduleSlotConstants.WeekMonday(weekStart);
            return Ok(_draftService.GetWeekSlotTemplate(monday));
        }

        [HttpGet("trainer/{trainerId}/group-slots")]
        public async Task<ActionResult<TrainerGroupSlotWeekDto>> GetGroupSlotsWeek(int trainerId, [FromQuery] DateTime weekStart)
        {
            if (!await CanAccessTrainerAsync(trainerId)) return Forbid();
            return Ok(await _draftService.GetTrainerGroupSlotsWeekAsync(trainerId, weekStart));
        }

        [HttpGet("trainer/{trainerId}/personal-slots")]
        public async Task<ActionResult<PersonalSlotsDayDto>> GetPersonalSlots(
            int trainerId, [FromQuery] DateTime weekStart, [FromQuery] DateTime? day = null)
        {
            if (!await CanAccessTrainerAsync(trainerId)) return Forbid();
            var targetDay = day ?? weekStart;
            return Ok(await _draftService.GetTrainerPersonalSlotsDayAsync(trainerId, targetDay));
        }

        [HttpGet("trainer/{trainerId}/directions")]
        public async Task<ActionResult<List<TypeClassDto>>> GetTrainerDirections(int trainerId)
        {
            if (!await CanAccessTrainerAsync(trainerId)) return Forbid();
            return Ok(await _draftService.GetTrainerDirectionsAsync(trainerId));
        }

        [HttpPost("group/draft")]
        public async Task<IActionResult> CreateGroupDraft([FromBody] CreateGroupDraftDto dto)
        {
            if (!await CanAccessTrainerAsync(dto.TrainerId)) return Forbid();
            var (ok, error, id) = await _draftService.CreateGroupDraftAsync(dto);
            if (!ok) return BadRequest(error);
            return Ok(new { id });
        }

        [HttpDelete("group/draft/{id}")]
        public async Task<IActionResult> DeleteGroupDraft(int id, [FromQuery] int trainerId)
        {
            if (!await CanAccessTrainerAsync(trainerId)) return Forbid();
            var (ok, error) = await _draftService.DeleteGroupDraftAsync(id, trainerId);
            return ok ? NoContent() : BadRequest(error);
        }

        [HttpPost("personal/draft")]
        public async Task<IActionResult> CreatePersonalDraft([FromBody] CreatePersonalDraftDto dto)
        {
            if (!await CanAccessTrainerAsync(dto.TrainerId)) return Forbid();
            var (ok, error, id) = await _draftService.CreatePersonalDraftAsync(dto);
            if (!ok) return BadRequest(error);
            return Ok(new { id });
        }

        [HttpDelete("personal/draft/{id}")]
        public async Task<IActionResult> DeletePersonalDraft(int id, [FromQuery] int trainerId)
        {
            if (!await CanAccessTrainerAsync(trainerId)) return Forbid();
            var (ok, error) = await _draftService.DeletePersonalDraftAsync(id, trainerId);
            return ok ? NoContent() : BadRequest(error);
        }

        private async Task<bool> CanAccessTrainerAsync(int trainerId)
        {
            if (User.IsInRole("Admin")) return true;
            if (!User.IsInRole("Trainer")) return false;
            return await _draftService.TrainerBelongsToUserAsync(trainerId, User.GetUserId());
        }
    }
}
