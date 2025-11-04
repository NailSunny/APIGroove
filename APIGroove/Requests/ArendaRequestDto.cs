namespace APIGroove.Requests
{
    public class ArendaRequestDto
    {
        public int UserId { get; set; }
        public DateTime Date { get; set; }
        public int StartHour { get; set; } // от 9 до 21
        public int DurationHours { get; set; } // 1 - 4
    }
}
