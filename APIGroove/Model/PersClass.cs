using System.ComponentModel.DataAnnotations;

namespace APIGroove.Model
{
    public class PersClass
    {
        [Key]
        public int Id_pers_class { get; set; }
        /// <summary>Клиент, записанный на занятие (nullable для свободного слота).</summary>
        public int? Id_user { get; set; }
        /// <summary>Id_user тренера (Role = Trainer).</summary>
        public int Id_user_trainer { get; set; }
        /// <summary>Направление; задаётся при записи клиента, для свободного слота может быть null.</summary>
        public int? Id_type { get; set; }
        public DateTime Date_pers_class { get; set; }
        public int Id_hall { get; set; }
        public int Duration { get; set; } = 60;
        /// <summary>Pending, Present, Absent</summary>
        public string Attendance { get; set; } = "Pending";
        /// <summary>Draft — черновик, Published — видно клиентам.</summary>
        public string Status { get; set; } = ScheduleStatus.Published;

        public User? User { get; set; }
        public User? TrainerUser { get; set; }
        public TypeClass? Type { get; set; }
        public Hall? Hall { get; set; }
    }
}
