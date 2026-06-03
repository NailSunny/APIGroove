namespace APIGroove.Requests
{
    public class GroupClassScheduleDto
    {
        public int Id { get; set; }
        public TimeSpan Time { get; set; }
        public string HallNumber { get; set; }
        public int Duration { get; set; }
        public string TrainerName { get; set; }
        public string TrainerSurname { get; set; }
        public string Direction { get; set; } = "";
        public int RegisteredCount { get; set; }
        public int MaxCapacity { get; set; }
    }
}
