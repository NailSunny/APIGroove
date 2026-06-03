using System.ComponentModel.DataAnnotations;

namespace APIGroove.Model
{
    public class Hall
    {
        [Key]
        public int Id_hall { get; set; }
        public string? Number_hall { get; set; }
        public bool Is_Rentable { get; set; }
        public string? PhotoUrl { get; set; }
        public string? Parameters { get; set; }

        public ICollection<GroupClass>? GroupClasses { get; set; }
        public ICollection<PersClass>? PersClasses { get; set; }
        public ICollection<ArendaHall>? ArendaHalls { get; set; }
    }
}
