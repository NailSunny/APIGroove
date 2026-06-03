using APIGroove.Interfaces;
using APIGroove.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace APIGroove.Controllers
{
    [ApiController]
    [Route("api/halls")]
    [Authorize(Roles = "Admin")]
    public class HallsController : ControllerBase
    {
        private readonly IHallService _service;

        public HallsController(IHallService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var hall = await _service.GetByIdAsync(id);
            return hall == null ? NotFound() : Ok(hall);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateHallDto dto)
        {
            if (!ModelState.IsValid) return BadRequest(ModelState);
            var hall = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = hall!.Id_hall }, hall);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateHallDto dto)
        {
            var hall = await _service.UpdateAsync(id, dto);
            return hall == null ? NotFound() : Ok(hall);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                var ok = await _service.DeleteAsync(id);
                return ok ? NoContent() : NotFound();
            }
            catch (DbUpdateException)
            {
                return Conflict("Cannot delete hall with related records");
            }
        }
    }
}
