using System.ComponentModel.DataAnnotations;

namespace APIGroove.Model
{
    public class Sostav
    {
        [Key]
        public int Id_sostav { get; set; }
        public int Id_purchase { get; set; }
        public int Id_abonement { get; set; }
        public int Kol { get; set; }

        public Purchase? Purchase { get; set; }
        public Abonement? Abonement { get; set; }
    }
}
