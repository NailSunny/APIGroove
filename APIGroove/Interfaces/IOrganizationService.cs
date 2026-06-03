using APIGroove.Requests;

namespace APIGroove.Interfaces
{
    public interface IOrganizationService
    {
        Task<OrganizationDto> GetAdminAsync(HttpRequest request);
        Task<OrganizationDto> UpdateAdminAsync(string? address, string? phone, string? vkUrl, IFormFile? logoFile, HttpRequest request);
        Task<ClientOrganizationDto> GetClientAsync(HttpRequest request);
        Task<OrganizationHallDto?> UploadHallPhotoAsync(int hallId, IFormFile file, HttpRequest request);
        Task<bool> DeleteHallPhotoAsync(int hallId);
    }
}
