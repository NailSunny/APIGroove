using System.ComponentModel.DataAnnotations;

namespace APIGroove.Requests
{
    public class CreateTrainerDto
    {
        [Required]
        public string NameTrainer { get; set; } = "";
        [Required]
        public string FamiliaTrainer { get; set; } = "";
        [Required]
        public string Patronymic { get; set; } = "";
        [Required]
        public DateTime DateOfBirth { get; set; }
        public string? Information { get; set; }
        public string? Photo { get; set; }
        public List<int>? TypeClassIds { get; set; }
        public string Email { get; set; } = "";
        [Required, MinLength(4)]
        public string Password { get; set; } = "";
        public string? Phone { get; set; }
    }
}
