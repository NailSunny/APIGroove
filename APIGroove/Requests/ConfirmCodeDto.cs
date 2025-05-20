using System.ComponentModel.DataAnnotations;

namespace APIGroove.Requests
{
    public class ConfirmCodeDto
    {
        [Required]
        [RegularExpression(@"^\+7\(\d{3}\)\d{3}-\d{2}-\d{2}$", ErrorMessage = "Телефон должен быть в формате +7(***)***-**-**")]
        public string Phone { get; set; }
        public string Code { get; set; }
    }
}
