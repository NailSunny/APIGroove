using APIGroove.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIGroove.Controllers
{
    [ApiController]
    [Route("api/client/news-banners")]
    [Authorize(Roles = "Client")]
    public class ClientNewsBannersController : ControllerBase
    {
        private readonly INewsBannerService _service;

        public ClientNewsBannersController(INewsBannerService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetActive()
        {
            return Ok(await _service.GetActiveForClientAsync(Request));
        }
    }
}
