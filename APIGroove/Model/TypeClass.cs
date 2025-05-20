using System.ComponentModel.DataAnnotations;

namespace APIGroove.Model
{
    public class TypeClass
    {
        [Key]
        public int Id_type { get; set; }
        public string? Name_type { get; set; }
        public string? Discription { get; set; }

        public ICollection<Abonement>? Abonements { get; set; }
        public ICollection<GroupClass>? GroupClasses { get; set; }
        public ICollection<PersClass>? PersClasses { get; set; }
    }
}
