namespace APIGroove.Requests
{
    public class UpdateAbonementDto
    {
        public string? Name_abonement { get; set; }
        public int? Id_type { get; set; }
        /// <summary>true — сбросить привязку к направлению (любое направление).</summary>
        public bool? UniversalDirection { get; set; }
        public bool? Is_private { get; set; }
        public string? Duration { get; set; }
        public int? Price { get; set; }
        public string? Photo { get; set; }
        public int? Kol_classes { get; set; }
    }
}
