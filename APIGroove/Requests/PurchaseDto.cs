namespace APIGroove.Requests
{
    public class PurchaseDto
    {
        public int Id_purchase { get; set; }
        public DateTime Date_purchase { get; set; }
        public int? Discount { get; set; }
        public List<PurchaseItemDto> Items { get; set; }
        public int TotalBeforeDiscount { get; set; }
        public int TotalAfterDiscount { get; set; }
        public string Status { get; set; } = "Active";
        public bool CanCancel { get; set; }
    }
}
