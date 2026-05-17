using APIGroove.Interfaces;
using APIGroove.Requests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIGroove.Controllers
{
    [ApiController]
    [Route("api/users")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly IUserService _userService;

        public UsersController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet("me")]
        public async Task<IActionResult> GetMyProfile()
        {
            var userId = User.GetUserId(); // 👈 из токена
            var user = await _userService.GetUserByIdAsync(userId);

            return user != null ? Ok(user) : NotFound();
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetUser(int id)
        {
            var user = await _userService.GetUserByIdAsync(id);
            return user != null ? Ok(user) : NotFound();
        }

        [HttpPut("me")]
        public async Task<IActionResult> UpdateProfile(UpdateProfileDto dto)
        {
            var userId = User.GetUserId();

            var result = await _userService.UpdateProfileAsync(userId, dto);
            return result ? Ok("Profile updated") : NotFound();
        }

        [HttpPost("upload-photo")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UploadPhoto(IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest(new { error = "Файл не выбран" });

            var userId = User.GetUserId();

            var uploadsFolder = Path.Combine("wwwroot", "uploads");
            Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var baseUrl = $"{Request.Scheme}://{Request.Host}";
            var fileUrl = $"{baseUrl}/uploads/{fileName}";

            await _userService.UpdatePhotoAsync(userId, fileUrl);

            return Ok(new { url = fileUrl });   // ✅ теперь возвращает JSON
        }

        [HttpPost("upload-photo-base64")]
        public async Task<IActionResult> UploadPhotoBase64([FromBody] ImageUploadDto dto)
        {
            // 1. Валидация входных данных
            if (dto == null || string.IsNullOrWhiteSpace(dto.Base64Image))
                return BadRequest(new { error = "Изображение не передано" });

            // 2. Убираем возможный префикс data:image/png;base64,
            string base64 = dto.Base64Image;
            if (base64.Contains(","))
                base64 = base64.Substring(base64.IndexOf(",") + 1);

            byte[] imageBytes;
            try
            {
                imageBytes = Convert.FromBase64String(base64);
            }
            catch (FormatException)
            {
                return BadRequest(new { error = "Некорректный формат Base64" });
            }

            // 3. Проверка размера (например, не более 5 МБ)
            const int maxSize = 5 * 1024 * 1024; // 5 MB
            if (imageBytes.Length > maxSize)
                return BadRequest(new { error = "Файл слишком большой (макс. 5 МБ)" });

            // 4. Определяем расширение файла
            string extension = (dto.FileExtension ?? "jpg").TrimStart('.');
            if (!new[] { "jpg", "jpeg", "png", "gif", "webp" }.Contains(extension.ToLower()))
                extension = "jpg";

            // 5. Генерация уникального имени и пути
            var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads");
            if (!Directory.Exists(uploadsFolder))
                Directory.CreateDirectory(uploadsFolder);

            var fileName = $"{Guid.NewGuid()}.{extension}";
            var filePath = Path.Combine(uploadsFolder, fileName);

            // 6. Сохраняем файл на диск
            await System.IO.File.WriteAllBytesAsync(filePath, imageBytes);

            // 7. Формируем публичный URL
            var request = HttpContext.Request;
            var baseUrl = $"{request.Scheme}://{request.Host}";
            var fileUrl = $"{baseUrl}/uploads/{fileName}";

            // 8. Обновляем запись в БД (через существующий сервис)
            var userId = User.GetUserId(); // ваш extension-метод
            var updateResult = await _userService.UpdatePhotoAsync(userId, fileUrl);

            if (!updateResult)
                return NotFound(new { error = "Пользователь не найден" });

            // 9. Возвращаем URL загруженного файла
            return Ok(new { url = fileUrl });
        }
        public class ImageUploadDto
        {
            public string Base64Image { get; set; }
            // Опционально: можно передать расширение файла, если оно важно
            public string FileExtension { get; set; } // например "jpg", "png"
        }

    }

}
