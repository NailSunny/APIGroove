namespace APIGroove.Requests
{
    public class UserAbonementDto
    {
        public int IdPurchase { get; set; }          // <-- добавлено
        public string AbonementName { get; set; }
        public string Status { get; set; }
        public int Ostatok { get; set; }
        public DateTime DateActivation { get; set; }
        public DateTime DateEnd { get; set; }
        public int TotalClasses { get; set; }
    }
}
