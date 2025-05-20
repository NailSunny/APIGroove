using APIGroove.Interfaces;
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
    }
}
