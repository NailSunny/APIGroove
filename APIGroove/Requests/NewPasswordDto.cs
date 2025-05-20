using System.ComponentModel.DataAnnotations;

namespace APIGroove.Requests
{
    public class NewPasswordDto
    {
        [Required]
        [RegularExpression(@"^\+7\(\d{3}\)\d{3}-\d{2}-\d{2}$", ErrorMessage = "Телефон должен быть в формате +7(***)***-**-**")]
        public string Phone { get; set; }
        [Required]
        [MinLength(6, ErrorMessage = "Пароль должен содержать минимум 6 символов")]
        public string NewPassword { get; set; }
    }
}
