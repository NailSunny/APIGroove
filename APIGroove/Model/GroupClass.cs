using System.ComponentModel.DataAnnotations;

namespace APIGroove.Model
{
    public class GroupClass
    {
        [Key]
        public int Id_group_class { get; set; }
        public int Id_type { get; set; }
        public int Id_trainer { get; set; }
        public DateTime DateTime_start { get; set; }
        public int Duration { get; set; }
        public int Id_hall { get; set; }

        public TypeClass? Type { get; set; }
        public Trainer? Trainer { get; set; }
        public Hall? Hall { get; set; }
    }
}
