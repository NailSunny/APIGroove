using APIGroove.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIGroove.Controllers
{
    [ApiController]
    [Route("api/purchases")]
    [Authorize(Roles = "Admin")]
    public class PurchasesController : ControllerBase
    {
        private readonly IPurchaseService _purchaseService;

        public PurchasesController(IPurchaseService purchaseService)
        {
            _purchaseService = purchaseService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll(
            [FromQuery] DateTime? from,
            [FromQuery] DateTime? to,
            [FromQuery] string? search)
        {
            var purchases = await _purchaseService.GetAllAdminAsync(from, to, search);
            return Ok(purchases);
        }

        [HttpPost("{purchaseId}/cancel")]
        public async Task<IActionResult> Cancel(int purchaseId)
        {
            var ok = await _purchaseService.CancelPurchaseAsync(purchaseId);
            return ok ? Ok("Purchase cancelled and refunded") : BadRequest("Purchase not found or already cancelled");
        }
    }
}
