using System.ComponentModel.DataAnnotations;

namespace APIGroove.Requests.SMS_Dto
{
    public class VerifyResetCodeDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }

        [Required]
        public string Code { get; set; }
    }
}
