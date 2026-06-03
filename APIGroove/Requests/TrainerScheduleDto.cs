namespace APIGroove.Requests
{
    public class TrainerGroupLessonDto
    {
        public int Id { get; set; }
        public string Direction { get; set; } = "";
        public string Time { get; set; } = "";
        public int Duration { get; set; } = 60;
        public string Hall { get; set; } = "";
        public int RegisteredCount { get; set; }
        public int MaxCapacity { get; set; }
    }

    public class TrainerPersonalLessonDto
    {
        public int Id { get; set; }
        public string ClientShortName { get; set; } = "";
        public string Direction { get; set; } = "";
        public string Time { get; set; } = "";
        public int Duration { get; set; } = 60;
        public string Hall { get; set; } = "";
    }

    public class TrainerProfileDto
    {
        public int Id_trainer { get; set; }
        public string Name_trainer { get; set; } = "";
        public string Familia_trainer { get; set; } = "";
        public string? Patronymic { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Phone { get; set; }
        public string? Email { get; set; }
        public string? Photo { get; set; }
        public string? Information { get; set; }
    }

    public class UpdateTrainerProfileDto
    {
        public string? Name_trainer { get; set; }
        public string? Familia_trainer { get; set; }
        public string? Patronymic { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string? Phone { get; set; }
        public string? Information { get; set; }
        public string? Photo { get; set; }
    }

}
