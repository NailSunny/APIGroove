using APIGroove.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIGroove.Controllers
{
    [ApiController]
    [Route("api/client/organization")]
    [Authorize(Roles = "Client")]
    public class ClientOrganizationController : ControllerBase
    {
        private readonly IOrganizationService _service;

        public ClientOrganizationController(IOrganizationService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Get()
        {
            return Ok(await _service.GetClientAsync(Request));
        }
    }
}
