using System.ComponentModel.DataAnnotations;

namespace APIGroove.Model
{
    public class ActiveAbonement
    {
        [Key]
        public int Id_active { get; set; }
        public int Id_user { get; set; }
        public int Id_abonement { get; set; }
        public int Ostatok { get; set; }
        public DateTime Date_activation { get; set; }
        public DateTime Date_end { get; set; }

        public User? User { get; set; }
        public Abonement? Abonement { get; set; }
        public ICollection<RegistryList>? RegistryLists { get; set; }
    }
}
