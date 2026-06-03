using APIGroove.DataBaseContext;
using APIGroove.Helpers;
using APIGroove.Interfaces;
using APIGroove.Model;
using APIGroove.Requests;
using Microsoft.EntityFrameworkCore;

namespace APIGroove.Service
{
    public class NewsBannerService : INewsBannerService
    {
        private readonly ApplicationDbContext _context;

        public NewsBannerService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<NewsBannerDto>> GetAllAdminAsync(HttpRequest request)
        {
            var items = await _context.NewsBanners
                .OrderBy(b => b.DisplayOrder)
                .ThenBy(b => b.Id)
                .ToListAsync();
            return items.Select(b => MapAdmin(b, request)).ToList();
        }

        public async Task<NewsBannerDto?> CreateAsync(IFormFile file, int displayOrder, bool isActive, HttpRequest request)
        {
            var relativePath = await ImageStorageHelper.SaveImageAsync(file, ImageStorageHelper.BannersSubFolder);
            var now = DateTime.UtcNow;
            var banner = new NewsBanner
            {
                ImageUrl = relativePath,
                DisplayOrder = displayOrder,
                IsActive = isActive,
                CreatedAt = now,
                UpdatedAt = now
            };
            _context.NewsBanners.Add(banner);
            await _context.SaveChangesAsync();
            return MapAdmin(banner, request);
        }

        public async Task<NewsBannerDto?> UpdateAsync(int id, IFormFile? file, int displayOrder, bool isActive, HttpRequest request)
        {
            var banner = await _context.NewsBanners.FindAsync(id);
            if (banner == null) return null;

            if (file != null && file.Length > 0)
            {
                ImageStorageHelper.DeleteImageIfExists(banner.ImageUrl);
                banner.ImageUrl = await ImageStorageHelper.SaveImageAsync(file, ImageStorageHelper.BannersSubFolder);
            }

            banner.DisplayOrder = displayOrder;
            banner.IsActive = isActive;
            banner.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
            return MapAdmin(banner, request);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var banner = await _context.NewsBanners.FindAsync(id);
            if (banner == null) return false;

            ImageStorageHelper.DeleteImageIfExists(banner.ImageUrl);
            _context.NewsBanners.Remove(banner);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<ClientNewsBannerDto>> GetActiveForClientAsync(HttpRequest request)
        {
            var items = await _context.NewsBanners
                .Where(b => b.IsActive)
                .OrderBy(b => b.DisplayOrder)
                .ThenBy(b => b.Id)
                .ToListAsync();

            return items.Select(b => new ClientNewsBannerDto
            {
                Id = b.Id,
                DisplayOrder = b.DisplayOrder,
                ImageUrl = ImageStorageHelper.ToClientImagePath(b.ImageUrl) ?? string.Empty
            }).ToList();
        }

        private static NewsBannerDto MapAdmin(NewsBanner banner, HttpRequest request) => new()
        {
            Id = banner.Id,
            ImageUrl = ImageStorageHelper.ToPublicUrl(request, banner.ImageUrl),
            DisplayOrder = banner.DisplayOrder,
            IsActive = banner.IsActive,
            CreatedAt = banner.CreatedAt,
            UpdatedAt = banner.UpdatedAt
        };
    }
}
