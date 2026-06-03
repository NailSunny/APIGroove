namespace APIGroove.Requests
{
    public class AdminWeekScheduleDto
    {
        public DateTime WeekStart { get; set; }
        public List<string> SlotTimes { get; set; } = new();
        public List<AdminWeekDayColumnDto> Days { get; set; } = new();
        public bool HasDraft { get; set; }
        public bool IsFullyPublished { get; set; }
    }

    public class AdminWeekDayColumnDto
    {
        public DateTime Date { get; set; }
        public List<AdminWeekCellDto> Cells { get; set; } = new();
    }

    public class AdminWeekCellDto
    {
        public string StartTime { get; set; } = "";
        public AdminWeekLessonDto? Lesson { get; set; }
    }

    public class AdminWeekLessonDto
    {
        public int Id { get; set; }
        public string LessonType { get; set; } = ""; // group, personal
        public string Direction { get; set; } = "";
        public int? DirectionId { get; set; }
        public string Trainer { get; set; } = "";
        public int TrainerId { get; set; }
        public string Hall { get; set; } = "";
        public int HallId { get; set; }
        public string Status { get; set; } = "";
        public string? Client { get; set; }
        public int RegisteredCount { get; set; }
        public int MaxCapacity { get; set; }
        public string? Places { get; set; }
        public int TrainerColorIndex { get; set; }
    }

    public class ScheduleValidationResultDto
    {
        public List<string> Errors { get; set; } = new();
        public List<string> Warnings { get; set; } = new();
        public int EmptyGroupSlots { get; set; }
        public int TotalGroupSlots { get; set; }
        public bool CanPublish => !Errors.Any();
    }

    public class PublishScheduleResultDto
    {
        public bool Success { get; set; }
        public string Message { get; set; } = "";
        public List<string> Warnings { get; set; } = new();
        public int PublishedGroup { get; set; }
        public int PublishedPersonal { get; set; }
    }

    public class AdminCreateGroupDraftDto
    {
        public int TrainerId { get; set; }
        public DateTime Date { get; set; }
        public string StartTime { get; set; } = "";
        public int DirectionId { get; set; }
        public int HallId { get; set; }
    }

    public class AdminUpdateGroupDraftDto
    {
        public int? TrainerId { get; set; }
        public int? DirectionId { get; set; }
        public int? HallId { get; set; }
        public string? StartTime { get; set; }
        public DateTime? Date { get; set; }
    }

    public class AdminCreatePersonalDraftDto
    {
        public int TrainerId { get; set; }
        public DateTime Date { get; set; }
        public string StartTime { get; set; } = "";
        public int? DirectionId { get; set; }
        public int HallId { get; set; }
    }

    public class AdminUpdatePersonalDraftDto
    {
        public int? TrainerId { get; set; }
        public int? DirectionId { get; set; }
        public int? HallId { get; set; }
        public string? StartTime { get; set; }
        public DateTime? Date { get; set; }
    }
}
