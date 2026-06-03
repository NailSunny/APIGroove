namespace APIGroove.Requests
{
    public class UserDto
    {
        public int Id_user { get; set; }
        public string Name_user { get; set; }
        public string Familia_user { get; set; }
        public string? Patronymic { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public string? Photo { get; set; }
        public int Balance { get; set; }
        public string Role { get; set; } = "Client";
        public int? TrainerId { get; set; }
    }

}
