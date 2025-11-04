using APIGroove.Interfaces;
using APIGroove.Requests;
using Microsoft.AspNetCore.Mvc;

namespace APIGroove.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RegistryGroupController : ControllerBase
    {
        private readonly IRegistryGroupService _registrygroupService;

        public RegistryGroupController(IRegistryGroupService registrygroupService)
        {
            _registrygroupService = registrygroupService;
        }

        [HttpPost("group-class")]
        public async Task<ActionResult<string>> RegisterToGroupClass(RegisterGroupClassRequest request)
        {
            var result = await _registrygroupService.RegisterUserToGroupClassAsync(request);
            return Ok(new { message = result });
        }
    }
}
