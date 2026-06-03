using APIGroove.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace APIGroove.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserAbonementController : ControllerBase
    {
        private readonly IUserAbonementService _service;

        public UserAbonementController(IUserAbonementService service)
        {
            _service = service;
        }

        [HttpGet("{userId}")]
        public async Task<IActionResult> GetAbonements(int userId)
        {
            var abonements = await _service.GetUserAbonementsAsync(userId);
            return Ok(abonements);
        }
    }
}
