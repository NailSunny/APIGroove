namespace APIGroove.Requests
{
    public class ClientDto
    {
        public int Id { get; set; }
        public string? Name_user { get; set; }
        public string? Familia_user { get; set; }
        public string? Patronymic { get; set; }
        public DateTime? DateOfBirth { get; set; }
        public string FullName { get; set; } = "";
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public int Balance { get; set; }
    }
}
