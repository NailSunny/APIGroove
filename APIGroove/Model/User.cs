using System.ComponentModel.DataAnnotations;

namespace APIGroove.Model
{
    public class User
    {
        [Key]
        public int Id_user { get; set; }
        public string? Name_user { get; set; }
        public string? Familia_user { get; set; }
        public string? Patronymic { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public string? Photo { get; set; }
        /// <summary>Описание / стиль — только для тренеров (Role = Trainer).</summary>
        public string? Information { get; set; }
        public string? Password { get; set; }
        public int Balance { get; set; }

        public string Role { get; set; } = "Client";

        public ICollection<Purchase>? Purchases { get; set; }
        public ICollection<ActiveAbonement>? ActiveAbonements { get; set; }
        /// <summary>Персональные занятия, на которые записан клиент.</summary>
        public ICollection<PersClass>? PersClasses { get; set; }
        public ICollection<RegistryList>? RegistryLists { get; set; }
        public ICollection<ArendaHall>? ArendaHalls { get; set; }
        /// <summary>Групповые занятия, которые ведёт тренер.</summary>
        public ICollection<GroupClass>? GroupClasses { get; set; }
        /// <summary>Персональные слоты тренера.</summary>
        public ICollection<PersClass>? TrainerPersClasses { get; set; }
        public ICollection<TrainerTypeClass>? TrainerTypeClasses { get; set; }
    }
}
