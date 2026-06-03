using APIGroove.Interfaces;
using APIGroove.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIGroove.Controllers
{
    [ApiController]
    [Route("api/admin/schedule")]
    [Authorize(Roles = "Admin")]
    public class AdminScheduleController : ControllerBase
    {
        private readonly IAdminScheduleService _service;
        private readonly IAdminScheduleWeekService _weekService;

        public AdminScheduleController(IAdminScheduleService service, IAdminScheduleWeekService weekService)
        {
            _service = service;
            _weekService = weekService;
        }

        [HttpGet("group")]
        public async Task<IActionResult> GetGroup([FromQuery] DateTime date)
        {
            return Ok(await _service.GetGroupClassesByDateAsync(date));
        }

        [HttpGet("personal")]
        public async Task<IActionResult> GetPersonal([FromQuery] DateTime date)
        {
            return Ok(await _service.GetPersonalClassesByDateAsync(date));
        }

        [HttpGet("group/{groupClassId}/registrations")]
        public async Task<IActionResult> GetRegistrations(int groupClassId)
        {
            return Ok(await _service.GetGroupRegistrationsAsync(groupClassId));
        }

        [HttpPut("group/registrations/{registryId}/attendance")]
        public async Task<IActionResult> MarkGroupAttendance(int registryId, [FromBody] MarkAttendanceDto dto)
        {
            var ok = await _service.MarkGroupAttendanceAsync(registryId, dto.Attendance);
            return ok ? Ok() : NotFound();
        }

        [HttpPut("personal/{persClassId}/attendance")]
        public async Task<IActionResult> MarkPersonalAttendance(int persClassId, [FromBody] MarkAttendanceDto dto)
        {
            var ok = await _service.MarkPersonalAttendanceAsync(persClassId, dto.Attendance);
            return ok ? Ok() : NotFound();
        }

        [HttpGet("week")]
        public async Task<IActionResult> GetWeek([FromQuery] DateTime weekStart, [FromQuery] string type = "all")
        {
            return Ok(await _weekService.GetWeekAsync(weekStart, type));
        }

        [HttpPost("validate")]
        public async Task<IActionResult> ValidateWeek([FromQuery] DateTime weekStart)
        {
            return Ok(await _weekService.ValidateWeekAsync(weekStart));
        }

        [HttpPost("publish")]
        public async Task<IActionResult> PublishWeek([FromQuery] DateTime weekStart)
        {
            var result = await _weekService.PublishWeekAsync(weekStart);
            return result.Success ? Ok(result) : BadRequest(result);
        }

        [HttpPost("group/draft")]
        public async Task<IActionResult> AdminCreateGroup([FromBody] AdminCreateGroupDraftDto dto)
        {
            var (ok, error, id) = await _weekService.AdminCreateGroupAsync(dto);
            return ok ? Ok(new { id }) : BadRequest(error);
        }

        [HttpPut("group/draft/{id}")]
        public async Task<IActionResult> AdminUpdateGroup(int id, [FromBody] AdminUpdateGroupDraftDto dto)
        {
            var (ok, error) = await _weekService.AdminUpdateGroupAsync(id, dto);
            return ok ? Ok() : BadRequest(error);
        }

        [HttpDelete("group/draft/{id}")]
        public async Task<IActionResult> AdminDeleteGroup(int id)
        {
            var (ok, error) = await _weekService.AdminDeleteGroupAsync(id);
            return ok ? NoContent() : BadRequest(error);
        }

        [HttpPost("personal/draft")]
        public async Task<IActionResult> AdminCreatePersonal([FromBody] AdminCreatePersonalDraftDto dto)
        {
            var (ok, error, id) = await _weekService.AdminCreatePersonalAsync(dto);
            return ok ? Ok(new { id }) : BadRequest(error);
        }

        [HttpPut("personal/draft/{id}")]
        public async Task<IActionResult> AdminUpdatePersonal(int id, [FromBody] AdminUpdatePersonalDraftDto dto)
        {
            var (ok, error) = await _weekService.AdminUpdatePersonalAsync(id, dto);
            return ok ? Ok() : BadRequest(error);
        }

        [HttpDelete("personal/draft/{id}")]
        public async Task<IActionResult> AdminDeletePersonal(int id)
        {
            var (ok, error) = await _weekService.AdminDeletePersonalAsync(id);
            return ok ? NoContent() : BadRequest(error);
        }
    }
}
