using System.ComponentModel.DataAnnotations;

namespace APIGroove.Model
{
    public class GroupClass
    {
        [Key]
        public int Id_group_class { get; set; }
        public int Id_type { get; set; }
        /// <summary>Id_user тренера (Role = Trainer).</summary>
        public int Id_user { get; set; }
        public DateTime DateTime_start { get; set; }
        public int Duration { get; set; }
        public int Id_hall { get; set; }
        public int Max_capacity { get; set; } = 10;
        /// <summary>Draft — черновик (не виден клиентам), Published — опубликовано.</summary>
        public string Status { get; set; } = ScheduleStatus.Published;

        public TypeClass? Type { get; set; }
        public User? TrainerUser { get; set; }
        public Hall? Hall { get; set; }
    }
}
