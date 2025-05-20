using APIGroove.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace APIGroove.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ClassController : ControllerBase
    {
        private readonly IClassService _classService;

        public ClassController(IClassService classService)
        {
            _classService = classService;
        }

        [HttpGet("group")]
        public async Task<IActionResult> GetAllGroupClasses()
        {
            var result = await _classService.GetAllGroupClassesAsync();
            return Ok(result);
        }

        [HttpGet("trainer-available")]
        public async Task<IActionResult> GetTrainerAvailableHours(int trainerId, DateTime date)
        {
            try
            {
                var result = await _classService.GetTrainerAvailableHoursAsync(trainerId, date);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
