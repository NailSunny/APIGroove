using APIGroove;
using APIGroove.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIGroove.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PurchaseController : ControllerBase
    {
        private readonly IPurchaseService _purchaseService;

        public PurchaseController(IPurchaseService purchaseService)
        {
            _purchaseService = purchaseService;
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetUserPurchases(int userId)
        {
            var purchases = await _purchaseService.GetUserPurchasesAsync(userId);
            return Ok(purchases);
        }

        [Authorize(Roles = "Client")]
        [HttpPost("{purchaseId}/cancel")]
        public async Task<IActionResult> CancelPurchase(int purchaseId)
        {
            var userId = User.GetUserId();
            var (success, message) = await _purchaseService.CancelPurchaseByUserAsync(purchaseId, userId);
            return success ? Ok(new { message }) : BadRequest(new { message });
        }
    }
}
