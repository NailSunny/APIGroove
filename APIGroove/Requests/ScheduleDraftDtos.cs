namespace APIGroove.Requests
{
    public class WeekSlotTemplateDto
    {
        public DateTime WeekStart { get; set; }
        public List<DaySlotTemplateDto> Days { get; set; } = new();
    }

    public class DaySlotTemplateDto
    {
        public DateTime Date { get; set; }
        public string DayName { get; set; } = "";
        public List<string> SlotTimes { get; set; } = new();
    }

    public class TrainerGroupSlotWeekDto
    {
        public DateTime WeekStart { get; set; }
        public List<TrainerGroupDaySlotsDto> Days { get; set; } = new();
    }

    public class TrainerGroupDaySlotsDto
    {
        public DateTime Date { get; set; }
        public List<TrainerGroupSlotCellDto> Slots { get; set; } = new();
    }

    public class TrainerGroupSlotCellDto
    {
        public string StartTime { get; set; } = "";
        public string State { get; set; } = "Free"; // Free, Occupied, Mine
        public int? GroupClassId { get; set; }
        public string? Direction { get; set; }
        public string? Hall { get; set; }
        public int? DirectionId { get; set; }
        public int? HallId { get; set; }
        public string? Status { get; set; }
    }

    public class CreateGroupDraftDto
    {
        public int TrainerId { get; set; }
        public DateTime Date { get; set; }
        public string StartTime { get; set; } = "";
        public int DirectionId { get; set; }
        public int? HallId { get; set; }
    }

    public class CreatePersonalDraftDto
    {
        public int TrainerId { get; set; }
        public DateTime Date { get; set; }
        public string StartTime { get; set; } = "";
        /// <summary>Необязательно: направление выбирает клиент при записи.</summary>
        public int? DirectionId { get; set; }
        public int? HallId { get; set; }
    }

    public class PersonalSlotsDayDto
    {
        public DateTime Date { get; set; }
        public bool HasGroupClass { get; set; }
        public List<PersonalSlotCellDto> Slots { get; set; } = new();
    }

    public class PersonalSlotCellDto
    {
        public string StartTime { get; set; } = "";
        public string State { get; set; } = "Free"; // Free, Blocked, Mine
        public int? PersClassId { get; set; }
        public string? Direction { get; set; }
        public string? Hall { get; set; }
        public int? DirectionId { get; set; }
        public int? HallId { get; set; }
    }
}
