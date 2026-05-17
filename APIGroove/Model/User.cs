using System.ComponentModel.DataAnnotations;

namespace APIGroove.Model
{
    public class User
    {
        [Key]
        public int Id_user { get; set; }
        public string? Name_user { get; set; }
        public string? Familia_user { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Photo { get; set; }
        public string? Password { get; set; }
        public int Balance { get; set; }

        public string Role { get; set; } = "Client"; 

        public int? TrainerId { get; set; } 
        public Trainer? Trainer { get; set; }

        public ICollection<Purchase>? Purchases { get; set; }
        public ICollection<ActiveAbonement>? ActiveAbonements { get; set; }
        public ICollection<PersClass>? PersClasses { get; set; }
        public ICollection<RegistryList>? RegistryLists { get; set; }
        public ICollection<ArendaHall>? ArendaHalls { get; set; }
    }
}
