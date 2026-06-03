using System.ComponentModel.DataAnnotations;

namespace APIGroove.Requests
{
    public class CreateHallDto
    {
        [Required]
        public string Number_hall { get; set; } = "";
        public bool Is_Rentable { get; set; }
        public string? Parameters { get; set; }
    }
}
