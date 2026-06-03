using APIGroove;
using APIGroove.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIGroove.Controllers
{
    [ApiController]
    [Route("api/memberships")]
    [Authorize(Roles = "Client")]
    public class MembershipsController : ControllerBase
    {
        private readonly IMembershipService _membershipService;

        public MembershipsController(IMembershipService membershipService)
        {
            _membershipService = membershipService;
        }

        /// <summary>Заморозка активного абонемента (activeId — Id_active из списка абонементов).</summary>
        [HttpPost("{activeId}/freeze")]
        public async Task<IActionResult> Freeze(int activeId)
        {
            var userId = User.GetUserId();
            var (success, message) = await _membershipService.FreezeAsync(activeId, userId);
            return success ? Ok(new { message }) : BadRequest(new { message });
        }

        /// <summary>Разморозка абонемента.</summary>
        [HttpPost("{activeId}/unfreeze")]
        public async Task<IActionResult> Unfreeze(int activeId)
        {
            var userId = User.GetUserId();
            var (success, message) = await _membershipService.UnfreezeAsync(activeId, userId);
            return success ? Ok(new { message }) : BadRequest(new { message });
        }
    }
}
