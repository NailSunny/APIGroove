namespace APIGroove.Requests
{
    public class AvailableSlotDto
    {
        public string StartTime { get; set; } = "";
    }

    public class CreateHallRentalDto
    {
        public DateTime Date { get; set; }
        public int? HallId { get; set; }

        /// <summary>Несколько слотов в любой комбинации (по 1 часу каждый).</summary>
        public List<TimeSpan>? StartTimes { get; set; }

        /// <summary>Подряд идущие слоты: начало + количество часов (если StartTimes пуст).</summary>
        public TimeSpan? StartTime { get; set; }
        public int? DurationHours { get; set; }
    }

    public class CreateHallRentalResultDto
    {
        public List<HallRentalDto> Rentals { get; set; } = new();
        public int TotalPrice { get; set; }
    }

    public class HallRentalDto
    {
        public int Id { get; set; }
        public int HallId { get; set; }
        public string? HallNumber { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan StartTime { get; set; }
        public int DurationHours { get; set; }
        public int TotalPrice { get; set; }
        public string Status { get; set; } = "";
        public DateTime CreatedAt { get; set; }
    }

    public class ClientHallRentalDto
    {
        public int Id { get; set; }
        public DateTime DateArenda { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public int DurationHours { get; set; }
        public string? HallNumber { get; set; }
        public int Sum { get; set; }
        public string Status { get; set; } = "";
        public bool CanCancel { get; set; }
    }

    public class AdminHallRentalDto
    {
        public int Id { get; set; }
        public int HallId { get; set; }
        public string? HallNumber { get; set; }
        public DateTime Date { get; set; }
        public TimeSpan StartTime { get; set; }
        public int DurationHours { get; set; }
        public int TotalPrice { get; set; }
        public string Status { get; set; } = "";
        public string ClientName { get; set; } = "";
        public string? ClientPhone { get; set; }
        public bool CanCancel { get; set; }
    }
}
