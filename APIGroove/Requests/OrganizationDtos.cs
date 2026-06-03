namespace APIGroove.Requests
{
    public class OrganizationDto
    {
        public int Id { get; set; }
        public string? LogoUrl { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? VkUrl { get; set; }
        public DateTime UpdatedAt { get; set; }
        public List<OrganizationHallDto> Halls { get; set; } = new();
    }

    public class OrganizationHallDto
    {
        public int Id_hall { get; set; }
        public string? Number_hall { get; set; }
        public string? PhotoUrl { get; set; }
        public string? Parameters { get; set; }
    }

    public class ClientOrganizationDto
    {
        public string? LogoUrl { get; set; }
        public string? Address { get; set; }
        public string? Phone { get; set; }
        public string? VkUrl { get; set; }
        public List<OrganizationHallDto> Halls { get; set; } = new();
    }
}
