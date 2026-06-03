using System.ComponentModel.DataAnnotations;

namespace APIGroove.Requests
{
    public class CreateTypeClassDto
    {
        [Required]
        public string Name_type { get; set; } = "";
        public string? Discription { get; set; }
    }
}
