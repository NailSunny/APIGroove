using System.ComponentModel.DataAnnotations;

namespace APIGroove.Requests
{
    public class CreateClientDto
    {
        [Required]
        public string Name_user { get; set; } = "";
        [Required]
        public string Familia_user { get; set; } = "";
        [Required]
        public string Patronymic { get; set; } = "";
        [Required]
        public DateTime DateOfBirth { get; set; }
        [Required, EmailAddress]
        public string Email { get; set; } = "";
        public string? Phone { get; set; }
        [Required, MinLength(4)]
        public string Password { get; set; } = "";
    }
}
