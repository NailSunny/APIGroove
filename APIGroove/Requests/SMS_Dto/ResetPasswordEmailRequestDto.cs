using System.ComponentModel.DataAnnotations;

namespace APIGroove.Requests.SMS_Dto
{
    public class ResetPasswordEmailRequestDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
    }
}
