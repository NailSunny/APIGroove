using APIGroove.Interfaces;
using APIGroove.Requests;
using Microsoft.AspNetCore.Mvc;

namespace APIGroove.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonalTrainingController : ControllerBase
    {
        private readonly IPersonalTrainingService _service;

        public PersonalTrainingController(IPersonalTrainingService service)
        {
            _service = service;
        }

        [HttpPost("register")]
        public async Task<IActionResult> RegisterPersonalClass(RegisterPersClassRequest request)
        {
            var result = await _service.RegisterPersonalTrainingAsync(request);
            return Ok(new { message = result });
        }
    }
}
