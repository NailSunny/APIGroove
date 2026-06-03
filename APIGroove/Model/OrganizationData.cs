using System.ComponentModel.DataAnnotations;

namespace APIGroove.Model
{
    public class OrganizationData
    {
        [Key]
        public int Id { get; set; }
        public string? LogoUrl { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? VkUrl { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
