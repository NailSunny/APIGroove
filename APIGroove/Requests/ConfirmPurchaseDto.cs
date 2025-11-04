namespace APIGroove.Requests
{
    public class ConfirmPurchaseDto
    {
        public int UserId { get; set; }
        public int? Discount { get; set; } = 0; // при необходимости
    }
}
