using APIGroove.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace APIGroove.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class VisitLogController : ControllerBase
    {
        private readonly IVisitLogService _service;

        public VisitLogController(IVisitLogService service)
        {
            _service = service;
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetVisitLog(int userId)
        {
            var result = await _service.GetUserVisitLogAsync(userId);
            return result.Any() ? Ok(result) : NotFound("Записи не найдены");
        }
    }
}
