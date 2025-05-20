using System.ComponentModel.DataAnnotations;

namespace APIGroove.Model
{
    public class PersClass
    {
        [Key]
        public int Id_pers_class { get; set; }
        public int Id_user { get; set; }
        public int Id_trainer { get; set; }
        public int Id_type { get; set; }
        public DateTime Date_pers_class { get; set; }
        public int Id_hall { get; set; }

        public User? User { get; set; }
        public Trainer? Trainer { get; set; }
        public TypeClass? Type { get; set; }
        public Hall? Hall { get; set; }
    }
}
