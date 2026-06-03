using System.ComponentModel.DataAnnotations;

namespace APIGroove.Model
{
    public class ArendaHall
    {
        [Key]
        public int Id_arenda { get; set; }
        public int Id_user { get; set; }
        public int Id_hall { get; set; }
        public DateTime Date_start { get; set; }
        public DateTime Date_end { get; set; }
        public DateTime Date_arenda { get; set; }
        public int Price_hour { get; set; }
        public int Sum { get; set; }
        public bool Is_busy { get; set; }
        /// <summary>Количество последовательных слотов (часов аренды).</summary>
        public int Duration_hours { get; set; } = 1;
        /// <summary>Active, Cancelled.</summary>
        public string Status { get; set; } = HallRentalStatus.Active;

        public User? User { get; set; }
        public Hall? Hall { get; set; }
    }
}
