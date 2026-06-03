namespace APIGroove.Requests
{
    public class UserAbonementDto
    {
        public int IdActive { get; set; }
        public int IdPurchase { get; set; }
        public string AbonementName { get; set; } = "";
        public string Status { get; set; } = "";
        public int Ostatok { get; set; }
        public DateTime DateActivation { get; set; }
        public DateTime DateEnd { get; set; }
        public int TotalClasses { get; set; }
        public bool IsTrial { get; set; }
        public bool CanFreeze { get; set; }
        public bool CanUnfreeze { get; set; }
    }
}
