using System.ComponentModel.DataAnnotations;

namespace APIGroove.Model
{
    public class RegistryList
    {
        [Key]
        public int Id_registry { get; set; }
        public int Id_user { get; set; }
        public int Id_class { get; set; }
        public int Id_active { get; set; }
        public DateTime Date_registry { get; set; }

        public User? User { get; set; }
        public ActiveAbonement? ActiveAbonement { get; set; }
        public GroupClass? Class { get; set; }
    }
}
