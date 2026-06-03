using System.ComponentModel.DataAnnotations;

namespace APIGroove.Model
{
    public class Purchase
    {
        [Key]
        public int Id_purchase { get; set; }
        public int Id_user { get; set; }
        public int Summa { get; set; }
        public DateTime Date_purchase { get; set; }
        public int? Discount { get; set; }
        public string Status { get; set; } = MembershipStatus.Active;
        public DateTime? FreezeStartDate { get; set; }

        public User? User { get; set; }
        public ICollection<Sostav> Sostav { get; set; }
    }
}
