namespace APIGroove.Requests
{
    public class AdminGroupClassDto
    {
        public int Id { get; set; }
        public string Direction { get; set; } = "";
        public string Trainer { get; set; } = "";
        public string Hall { get; set; } = "";
        public string Time { get; set; } = "";
        public int RegisteredCount { get; set; }
        public int MaxCapacity { get; set; }
        public string Places { get; set; } = "";
    }
}
