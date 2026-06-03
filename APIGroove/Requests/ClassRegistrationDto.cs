namespace APIGroove.Requests
{
    public class ClassRegistrationDto
    {
        public int RegistryId { get; set; }
        public int UserId { get; set; }
        public string Client { get; set; } = "";
        public string RegistryDate { get; set; } = "";
        public string Subscription { get; set; } = "";
        public string Attendance { get; set; } = "Pending";
    }
}
