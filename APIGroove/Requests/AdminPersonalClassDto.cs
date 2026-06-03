namespace APIGroove.Requests
{
    public class AdminPersonalClassDto
    {
        public int Id { get; set; }
        public int RegistryId { get; set; }
        public string Client { get; set; } = "";
        public string Trainer { get; set; } = "";
        public string Hall { get; set; } = "";
        public string Time { get; set; } = "";
        public string RegistryDate { get; set; } = "";
        public string Subscription { get; set; } = "";
        public string Attendance { get; set; } = "Pending";
    }
}
