using APIGroove.Interfaces.SMS;
using APIGroove.Requests;
using APIGroove.Requests.SMS_Dto;
using Microsoft.AspNetCore.Mvc;

namespace APIGroove.Controllers.SMS_controller
{
    [ApiController]
    [Route("api/[controller]")]
    public class PasswordResetController : ControllerBase
    {
        private readonly IPasswordResetService _passwordResetService;

        public PasswordResetController(IPasswordResetService passwordResetService)
        {
            _passwordResetService = passwordResetService;
        }

        [HttpPost("request")]
        public async Task<IActionResult> RequestCode([FromBody] ResetPasswordRequestDto dto)
        {
            var result = await _passwordResetService.RequestPasswordResetAsync(dto.Phone);
            return result ? Ok("Код отправлен") : NotFound("Пользователь не найден");
        }


        [HttpPost("confirm")]
        public async Task<IActionResult> Confirm([FromBody] ConfirmCodeAndPasswordDto dto)
        {
            var success = await _passwordResetService.VerifyAndResetPasswordAsync(dto.Phone, dto.Code, dto.NewPassword);
            return success ? Ok("Пароль изменён") : BadRequest("Код неверный или истёк");
        }
    }

}
