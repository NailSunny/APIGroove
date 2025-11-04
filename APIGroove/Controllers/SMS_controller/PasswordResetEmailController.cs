using APIGroove.Interfaces.SMS;
using APIGroove.Requests.SMS_Dto;
using APIGroove.Requests;
using Microsoft.AspNetCore.Mvc;

namespace APIGroove.Controllers.SMS_controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class PasswordResetEmailController : ControllerBase
    {
        private readonly IPasswordEmailResetService _service;

        public PasswordResetEmailController(IPasswordEmailResetService service)
        {
            _service = service;
        }

        [HttpPost("request")]
        public async Task<IActionResult> RequestReset([FromBody] ResetPasswordEmailRequestDto dto)
        {
            var success = await _service.RequestPasswordResetAsync(dto.Email);
            return success ? Ok("Код отправлен") : NotFound("Пользователь не найден");
        }

        [HttpPost("confirm")]
        public async Task<IActionResult> Confirm([FromBody] ConfirmCodeAndPasswordEmailDto dto)
        {
            var success = await _service.VerifyAndResetPasswordAsync(dto.Email, dto.Code, dto.NewPassword);
            return success ? Ok("Пароль изменён") : BadRequest("Неверный код или пользователь");
        }
        [HttpPost("verify")]
        public async Task<IActionResult> Verify([FromBody] VerifyResetCodeDto dto)
        {
            var isValid = await _service.VerifyResetCodeAsync(dto.Email, dto.Code);
            return isValid ? Ok("Код верный") : BadRequest("Неверный код");
        }

    }
}
