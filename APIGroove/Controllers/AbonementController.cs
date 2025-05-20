using APIGroove.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace APIGroove.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AbonementController : ControllerBase
    {
        private readonly IAbonementService _service;

        public AbonementController(IAbonementService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAllAbonements()
        {
            var result = await _service.GetAllAbonementsAsync();
            return Ok(result);
        }
    }
}
