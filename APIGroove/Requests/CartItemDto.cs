namespace APIGroove.Requests
{
    public class CartItemDto
    {
        public int AbonementId { get; set; }
        public string AbonementName { get; set; } = null!;
        public int Price { get; set; }
        public int Quantity { get; set; }
        public int LineTotal { get; set; }
    }
}
