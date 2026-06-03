using System.ComponentModel.DataAnnotations;

namespace APIGroove.Requests
{
    public class CreateAbonementDto
    {
        [Required]
        public string Name_abonement { get; set; } = "";
        /// <summary>null — абонемент на любое направление.</summary>
        public int? Id_type { get; set; }
        public bool Is_private { get; set; }
        public string? Duration { get; set; }
        [Required]
        public int Price { get; set; }
        public string? Photo { get; set; }
        [Required]
        public int Kol_classes { get; set; }
        public bool Is_trial { get; set; }
    }
}
