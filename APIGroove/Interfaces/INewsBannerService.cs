using APIGroove.Requests;

namespace APIGroove.Interfaces
{
    public interface INewsBannerService
    {
        Task<List<NewsBannerDto>> GetAllAdminAsync(HttpRequest request);
        Task<NewsBannerDto?> CreateAsync(IFormFile file, int displayOrder, bool isActive, HttpRequest request);
        Task<NewsBannerDto?> UpdateAsync(int id, IFormFile? file, int displayOrder, bool isActive, HttpRequest request);
        Task<bool> DeleteAsync(int id);
        Task<List<ClientNewsBannerDto>> GetActiveForClientAsync(HttpRequest request);
    }
}
