namespace APIGroove.Requests
{
    public class TrainerDto
    {
        public int Id_trainer { get; set; }
        public string Name_trainer { get; set; }
        public string Familia_trainer { get; set; }
        public string? Patronymic { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string FullName { get; set; } = "";
        public string Photo { get; set; }
        public string Information { get; set; }
        public List<int> TypeClassIds { get; set; } = new();
        public List<string> DirectionNames { get; set; } = new();
        public string? Email { get; set; }
        public string? Phone { get; set; }
    }
}
