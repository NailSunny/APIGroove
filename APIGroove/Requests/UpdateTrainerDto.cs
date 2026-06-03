namespace APIGroove.Requests
{
    /// <summary>Тело PUT /api/Trainer/{id} — camelCase из Flutter.</summary>
    public class UpdateTrainerDto
    {
        public string FamiliaTrainer { get; set; } = "";
        public string NameTrainer { get; set; } = "";
        public string Patronymic { get; set; } = "";
        public DateTime? DateOfBirth { get; set; }
        public string? Information { get; set; }
        public string? Photo { get; set; }
        public List<int>? TypeClassIds { get; set; }
        public string? Email { get; set; }
        public string? Password { get; set; }
        public string? Phone { get; set; }
    }
}
