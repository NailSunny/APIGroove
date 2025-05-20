using System.ComponentModel.DataAnnotations;

namespace APIGroove.Requests
{
    public class LoginDto
    {
        [Required]
        [EmailAddress(ErrorMessage = "Неверный формат email")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Email должен быть в формате ***@***.com")]
        public string Email { get; set; }

        [Required]
        [MinLength(6, ErrorMessage = "Пароль должен содержать минимум 6 символов")]
        public string Password { get; set; }
    }
}
