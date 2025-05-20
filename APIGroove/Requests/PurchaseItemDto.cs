namespace APIGroove.Requests
{
    public class PurchaseItemDto
    {
        public string AbonementName { get; set; }
        public int Quantity { get; set; }
        public int UnitPrice { get; set; }
        public int Total => Quantity * UnitPrice;
    }
}
