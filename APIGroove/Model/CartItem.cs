using System.ComponentModel.DataAnnotations;

namespace APIGroove.Model
{
    public class CartItem
    {
        [Key]
        public int Id { get; set; }
        public int UserId { get; set; }
        public int AbonementId { get; set; }
        public int Quantity { get; set; } = 1;

        public User User { get; set; } = null!;
        public Abonement Abonement { get; set; } = null!;
    }

}
