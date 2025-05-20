using APIGroove.Interfaces;
using APIGroove.Requests;
using APIGroove.Service;
using Microsoft.AspNetCore.Mvc;

namespace APIGroove.Controllers
{
    [ApiController]
    [Route("api/auth")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register(RegisterDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var result = await _authService.RegisterAsync(dto);
            return result ? Ok("Registered") : BadRequest("User already exists");
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login(LoginDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var token = await _authService.LoginAsync(dto);
            return token != null ? Ok(token) : Unauthorized("Invalid credentials");
        }

        [HttpPost("send-code")]
        public async Task<IActionResult> SendCode([FromBody] ResetPasswordRequestDto dto)
        {
            
            var result = await _authService.SendResetCodeAsync(dto.Phone);
            return result ? Ok("Code sent") : NotFound("Phone not found");
        }

        [HttpPost("confirm-code")]
        public async Task<IActionResult> ConfirmCode([FromBody] ConfirmCodeDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var result = await _authService.ConfirmResetCodeAsync(dto.Phone, dto.Code);
            return result ? Ok("Code valid") : BadRequest("Invalid code");
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] NewPasswordDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);
            var result = await _authService.ResetPasswordAsync(dto.Phone, dto.NewPassword);
            return result ? Ok("Password changed") : NotFound("User not found");
        }
        [HttpGet("email-exists")]
        public async Task<IActionResult> CheckEmailExists([FromQuery] string email)
        {
            if (string.IsNullOrEmpty(email))
                return BadRequest("Email не задан");

            var exists = await _authService.EmailExistsAsync(email);
            return Ok(new { exists });
        }

    }

}
