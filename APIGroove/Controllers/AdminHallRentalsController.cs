using APIGroove.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIGroove.Controllers
{
    [ApiController]
    [Route("api/admin/hall-rentals")]
    [Authorize(Roles = "Admin")]
    public class AdminHallRentalsController : ControllerBase
    {
        private readonly IHallRentalService _service;

        public AdminHallRentalsController(IHallRentalService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> GetByDate(
            [FromQuery] DateTime date,
            [FromQuery] int? hallId)
        {
            var rentals = await _service.GetAdminRentalsAsync(date, hallId);
            return Ok(rentals);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Cancel(int id, [FromQuery] bool refund = true)
        {
            var ok = await _service.CancelRentalAsync(id, refund);
            return ok ? NoContent() : NotFound();
        }
    }
}
