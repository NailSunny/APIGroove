using APIGroove.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIGroove.Controllers
{
    [ApiController]
    [Route("api/admin")]
    [Authorize(Roles = "Admin")]
    public class AdminOrganizationController : ControllerBase
    {
        private readonly IOrganizationService _service;

        public AdminOrganizationController(IOrganizationService service)
        {
            _service = service;
        }

        [HttpGet("organization")]
        public async Task<IActionResult> GetOrganization()
        {
            return Ok(await _service.GetAdminAsync(Request));
        }

        [HttpPut("organization")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateOrganization(
            [FromForm] string? address,
            [FromForm] string? phone,
            [FromForm] string? vkUrl,
            IFormFile? logo)
        {
            try
            {
                var result = await _service.UpdateAdminAsync(address, phone, vkUrl, logo, Request);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost("halls/{hallId}/photo")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadHallPhoto(int hallId, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("Файл изображения обязателен");

            try
            {
                var hall = await _service.UploadHallPhotoAsync(hallId, file, Request);
                return hall == null ? NotFound() : Ok(hall);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpDelete("halls/{hallId}/photo")]
        public async Task<IActionResult> DeleteHallPhoto(int hallId)
        {
            var ok = await _service.DeleteHallPhotoAsync(hallId);
            return ok ? NoContent() : NotFound();
        }
    }
}
