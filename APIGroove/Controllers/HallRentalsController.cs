using APIGroove;
using APIGroove.Interfaces;
using APIGroove.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIGroove.Controllers
{
    [ApiController]
    [Route("api/hall-rentals")]
    [Authorize(Roles = "Client")]
    public class HallRentalsController : ControllerBase
    {
        private readonly IHallRentalService _service;

        public HallRentalsController(IHallRentalService service)
        {
            _service = service;
        }

        /// <summary>Свободные начальные слоты на дату (8:30 … 20:10).</summary>
        [HttpGet("available-slots")]
        public async Task<ActionResult<List<AvailableSlotDto>>> GetAvailableSlots(
            [FromQuery] DateTime date,
            [FromQuery] int? hallId)
        {
            try
            {
                var resolvedHallId = await _service.GetPersonalRentableHallIdAsync(hallId);
                var slots = await _service.GetAvailableSlotsAsync(date, resolvedHallId);
                return Ok(slots);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>Оформление аренды после «оплаты» (списание с баланса).</summary>
        [HttpPost]
        public async Task<ActionResult<CreateHallRentalResultDto>> CreateRental([FromBody] CreateHallRentalDto dto)
        {
            try
            {
                var result = await _service.CreateRentalAsync(User.GetUserId(), dto);
                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(ex.Message);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(ex.Message);
            }
        }

        /// <summary>Все аренды текущего клиента.</summary>
        [HttpGet("my")]
        public async Task<ActionResult<List<ClientHallRentalDto>>> GetMyRentals()
        {
            var list = await _service.GetClientRentalsAsync(User.GetUserId());
            return Ok(list);
        }

        /// <summary>Отмена своей аренды (не позднее чем за 24 ч до начала).</summary>
        [HttpDelete("{id}")]
        public async Task<IActionResult> CancelMyRental(int id)
        {
            var ok = await _service.CancelClientRentalAsync(id, User.GetUserId());
            if (!ok)
                return BadRequest("Аренду нельзя отменить (не найдена, уже отменена или менее 24 ч до начала).");
            return NoContent();
        }
    }
}
