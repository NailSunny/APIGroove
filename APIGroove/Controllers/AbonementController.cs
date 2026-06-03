using APIGroove.Interfaces;
using APIGroove.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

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

        [HttpGet("admin")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetAllAdmin()
        {
            return Ok(await _service.GetAllAdminAsync());
        }

        [HttpGet("admin/{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetByIdAdmin(int id)
        {
            var abonement = await _service.GetByIdAdminAsync(id);
            return abonement == null ? NotFound() : Ok(abonement);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateAbonementDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var abonement = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetByIdAdmin), new { id = abonement!.Id_abonement }, abonement);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateAbonementDto dto)
        {
            var abonement = await _service.UpdateAsync(id, dto);
            return abonement == null ? NotFound() : Ok(abonement);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var ok = await _service.DeleteAsync(id);
                return ok ? NoContent() : NotFound();
            }
            catch (DbUpdateException)
            {
                return Conflict("Cannot delete abonement with related records");
            }
        }
    }
}
