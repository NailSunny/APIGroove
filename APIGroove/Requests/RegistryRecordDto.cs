namespace APIGroove.Requests
{
    public class RegistryRecordDto
    {
        public int IdRegistry { get; set; }
        public string ClassType { get; set; } // Групповое / Персональное
        public DateTime StartDateTime { get; set; }
        public DateTime EndDateTime { get; set; }
        public int Duration { get; set; }
        public string HallNumber { get; set; }
        public string AbonementName { get; set; }
        public string Status { get; set; } // Прошедшее / Предстоящее
    }
}
