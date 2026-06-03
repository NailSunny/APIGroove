using System.ComponentModel.DataAnnotations;

namespace APIGroove.Requests
{
    public class UpdateClientDto
    {
        public string? Name_user { get; set; }
        public string? Familia_user { get; set; }
        public string? Patronymic { get; set; }
        public DateTime? DateOfBirth { get; set; }
        [EmailAddress]
        public string? Email { get; set; }
        public string? Phone { get; set; }
        public int? Balance { get; set; }
    }
}
