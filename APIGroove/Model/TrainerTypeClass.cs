using System.ComponentModel.DataAnnotations;

namespace APIGroove.Model
{
    /// <summary>Направления, которые ведёт тренер (User с Role = Trainer).</summary>
    public class TrainerTypeClass
    {
        [Key]
        public int Id { get; set; }
        public int Id_user { get; set; }
        public int Id_type { get; set; }

        public User? User { get; set; }
        public TypeClass? Type { get; set; }
    }
}
