using APIGroove;
using APIGroove.Interfaces;
using APIGroove.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
namespace APIGroove.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TrainerController : ControllerBase
    {
        private readonly ITrainerService _trainerService;

        public TrainerController(ITrainerService trainerService)
        {
            _trainerService = trainerService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] string? search)
        {
            var trainers = await _trainerService.GetAllTrainersAsync(search);
            return Ok(trainers);
        }

        [HttpGet("me")]
        [Authorize(Roles = "Trainer")]
        public async Task<IActionResult> GetMyProfile()
        {
            var profile = await _trainerService.GetMyProfileAsync(User.GetUserId());
            return profile == null ? NotFound() : Ok(profile);
        }

        [HttpPut("me")]
        [Authorize(Roles = "Trainer")]
        public async Task<IActionResult> UpdateMyProfile([FromBody] UpdateTrainerProfileDto dto)
        {
            var profile = await _trainerService.UpdateMyProfileAsync(User.GetUserId(), dto);
            return profile == null ? NotFound() : Ok(profile);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var trainer = await _trainerService.GetTrainerByIdAsync(id);
            if (trainer == null)
                return NotFound("Trainer not found");

            return Ok(trainer);
        }

        [HttpPost]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Create([FromBody] CreateTrainerDto dto)
        {
            if (dto == null)
                return BadRequest("Некорректные данные");

            if (string.IsNullOrWhiteSpace(dto.FamiliaTrainer) ||
                string.IsNullOrWhiteSpace(dto.NameTrainer) ||
                string.IsNullOrWhiteSpace(dto.Patronymic))
                return BadRequest("Заполните ФИО тренера");

            if (string.IsNullOrWhiteSpace(dto.Email))
                return BadRequest("Укажите email");

            if (string.IsNullOrWhiteSpace(dto.Password) || dto.Password.Length < 4)
                return BadRequest("Пароль не менее 4 символов");

            var trainer = await _trainerService.CreateAsync(dto);
            if (trainer == null)
                return BadRequest("Некорректный email или такой email уже занят");
            return CreatedAtAction(nameof(GetById), new { id = trainer.Id_trainer }, trainer);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateTrainerDto dto)
        {
            if (dto == null ||
                string.IsNullOrWhiteSpace(dto.FamiliaTrainer) ||
                string.IsNullOrWhiteSpace(dto.NameTrainer))
                return BadRequest("Укажите фамилию и имя тренера");

            var trainer = await _trainerService.UpdateAsync(id, dto);
            if (trainer == null)
            {
                var exists = await _trainerService.GetTrainerByIdAsync(id);
                return exists == null ? NotFound() : BadRequest("Email уже занят или некорректен");
            }
            return Ok(trainer);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var ok = await _trainerService.DeleteAsync(id);
            return ok ? NoContent() : NotFound("Тренер не найден");
        }
    }
}
