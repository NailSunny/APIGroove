namespace APIGroove.Requests
{
    public class VisitLogDto
    {
        public DateTime Date { get; set; }
        public int Duration { get; set; }
        public string Hall { get; set; }
        public string ClassType { get; set; }
        public string ClassKind { get; set; } // "Групповое" или "Персональное"
        public string AbonementName { get; set; }
    }
}
