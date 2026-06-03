using APIGroove.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIGroove.Controllers
{
    [ApiController]
    [Route("api/admin/news-banners")]
    [Authorize(Roles = "Admin")]
    public class AdminNewsBannersController : ControllerBase
    {
        private readonly INewsBannerService _service;

        public AdminNewsBannersController(INewsBannerService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAdminAsync(Request));
        }

        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Create(
            IFormFile file,
            [FromForm] int displayOrder,
            [FromForm] bool isActive = true)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Файл изображения обязателен");

            try
            {
                var banner = await _service.CreateAsync(file, displayOrder, isActive, Request);
                return CreatedAtAction(nameof(GetAll), new { id = banner!.Id }, banner);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPut("{id}")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Update(
            int id,
            IFormFile? file,
            [FromForm] int displayOrder,
            [FromForm] bool isActive)
        {
            try
            {
                var banner = await _service.UpdateAsync(id, file, displayOrder, isActive, Request);
                return banner == null ? NotFound() : Ok(banner);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _service.DeleteAsync(id);
            return ok ? NoContent() : NotFound();
        }
    }
}
