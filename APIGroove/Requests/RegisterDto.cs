using System.ComponentModel.DataAnnotations;

namespace APIGroove.Requests
{
    public class RegisterDto
    {
        [Required]
        public string Name_user { get; set; }

        [Required]
        public string Familia_user { get; set; }

        public string? Patronymic { get; set; }

        [Required(ErrorMessage = "Укажите дату рождения")]
        public DateTime DateOfBirth { get; set; }

        [Required]
        [EmailAddress(ErrorMessage = "Неверный формат email")]
        [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Email должен быть в формате ***@***.com")]
        public string Email { get; set; }

        [Required]
        [RegularExpression(@"^\+7\(\d{3}\)\d{3}-\d{2}-\d{2}$", ErrorMessage = "Телефон должен быть в формате +7(***)***-**-**")]
        public string Phone { get; set; }

        [Required]
        [MinLength(6, ErrorMessage = "Пароль должен содержать минимум 6 символов")]
        public string Password { get; set; }
        public string Role { get; set; } = "Client";
    }
}
