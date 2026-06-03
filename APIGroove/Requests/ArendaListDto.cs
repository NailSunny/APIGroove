namespace APIGroove.Requests
{
    public class ArendaListDto
    {
        public int IdArenda { get; set; }
        public DateTime DateArenda { get; set; }         // дата оформления
        public DateTime StartTime { get; set; }          // дата и время начала
        public DateTime EndTime { get; set; }            // дата и время конца
        public int DurationHours { get; set; }
        public string HallNumber { get; set; }
        public int Sum { get; set; }
        public string Status { get; set; } = "";
        public bool CanCancel { get; set; }
    }
}
