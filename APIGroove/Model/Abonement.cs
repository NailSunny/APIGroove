using System.ComponentModel.DataAnnotations;

namespace APIGroove.Model
{
    public class Abonement
    {
        [Key]
        public int Id_abonement { get; set; }
        public string? Name_abonement { get; set; }
        public int? Id_type { get; set; }
        public bool Is_private { get; set; }
        public string? Duration { get; set; }
        public int Price { get; set; }
        public string? Photo { get; set; }
        public int Kol_classes { get; set; }
        public bool IsTrial { get; set; }

        public TypeClass? Type { get; set; }
        public ICollection<Sostav>? Sostav { get; set; }
        public ICollection<ActiveAbonement>? ActiveAbonements { get; set; }
    }
}
