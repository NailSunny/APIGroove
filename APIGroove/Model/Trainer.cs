using System.ComponentModel.DataAnnotations;

namespace APIGroove.Model
{
    public class Trainer
    {
        [Key]
        public int Id_trainer { get; set; }
        public string? Name_trainer { get; set; }
        public string? Familia_trainer { get; set; }
        public string? Photo { get; set; }
        public string? Information { get; set; }
        public User? User { get; set; }

        public ICollection<GroupClass>? GroupClasses { get; set; }
        public ICollection<PersClass>? PersClasses { get; set; }
    }
}
