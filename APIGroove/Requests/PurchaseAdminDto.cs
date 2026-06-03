namespace APIGroove.Requests
{
    public class PurchaseAdminDto
    {
        public int Id_purchase { get; set; }
        public int Id_user { get; set; }
        public string ClientFullName { get; set; } = "";
        public string AbonementSummary { get; set; } = "";
        public DateTime Date_purchase { get; set; }
        public int Summa { get; set; }
        public int? Discount { get; set; }
        public string Status { get; set; } = "Active";
        public bool CanCancel { get; set; }
    }
}
