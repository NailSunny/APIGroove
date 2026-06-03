using APIGroove.DataBaseContext;
using APIGroove.Helpers;
using APIGroove.Interfaces;
using APIGroove.Model;
using APIGroove.Requests;
using Microsoft.EntityFrameworkCore;

namespace APIGroove.Service
{
    public class OrganizationService : IOrganizationService
    {
        private readonly ApplicationDbContext _context;

        public OrganizationService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<OrganizationDto> GetAdminAsync(HttpRequest request)
        {
            var org = await EnsureOrganizationAsync();
            var halls = await _context.Halls.OrderBy(h => h.Number_hall).ToListAsync();
            return MapOrganization(org, halls, request);
        }

        public async Task<OrganizationDto> UpdateAdminAsync(
            string? address, string? phone, string? vkUrl, IFormFile? logoFile, HttpRequest request)
        {
            var org = await EnsureOrganizationAsync();

            if (address != null) org.Address = address;
            if (phone != null) org.Phone = phone;
            if (vkUrl != null) org.VkUrl = vkUrl;

            if (logoFile != null && logoFile.Length > 0)
            {
                ImageStorageHelper.DeleteImageIfExists(org.LogoUrl);
                org.LogoUrl = await ImageStorageHelper.SaveImageAsync(logoFile, ImageStorageHelper.LogoSubFolder);
            }

            org.UpdatedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            var halls = await _context.Halls.OrderBy(h => h.Number_hall).ToListAsync();
            return MapOrganization(org, halls, request);
        }

        public async Task<ClientOrganizationDto> GetClientAsync(HttpRequest request)
        {
            var org = await EnsureOrganizationAsync();
            var halls = await _context.Halls.OrderBy(h => h.Number_hall).ToListAsync();
            return new ClientOrganizationDto
            {
                LogoUrl = ImageStorageHelper.ToClientImagePath(org.LogoUrl),
                Address = org.Address,
                Phone = org.Phone,
                VkUrl = org.VkUrl,
                Halls = halls.Select(MapHallForClient).ToList()
            };
        }

        public async Task<OrganizationHallDto?> UploadHallPhotoAsync(int hallId, IFormFile file, HttpRequest request)
        {
            var hall = await _context.Halls.FindAsync(hallId);
            if (hall == null) return null;

            ImageStorageHelper.DeleteImageIfExists(hall.PhotoUrl);
            hall.PhotoUrl = await ImageStorageHelper.SaveImageAsync(file, ImageStorageHelper.HallsSubFolder);
            await _context.SaveChangesAsync();
            return MapHall(hall, request);
        }

        public async Task<bool> DeleteHallPhotoAsync(int hallId)
        {
            var hall = await _context.Halls.FindAsync(hallId);
            if (hall == null) return false;

            ImageStorageHelper.DeleteImageIfExists(hall.PhotoUrl);
            hall.PhotoUrl = null;
            await _context.SaveChangesAsync();
            return true;
        }

        private async Task<OrganizationData> EnsureOrganizationAsync()
        {
            var org = await _context.OrganizationData
                .OrderBy(o => o.Id)
                .FirstOrDefaultAsync();
            if (org != null) return org;

            org = new OrganizationData
            {
                UpdatedAt = DateTime.UtcNow
            };
            _context.OrganizationData.Add(org);
            await _context.SaveChangesAsync();
            return org;
        }

        private static OrganizationDto MapOrganization(
            OrganizationData org, List<Hall> halls, HttpRequest request) => new()
        {
            Id = org.Id,
            LogoUrl = string.IsNullOrEmpty(org.LogoUrl)
                ? null
                : ImageStorageHelper.ToPublicUrl(request, org.LogoUrl),
            Address = org.Address,
            Phone = org.Phone,
            VkUrl = org.VkUrl,
            UpdatedAt = org.UpdatedAt,
            Halls = halls.Select(h => MapHall(h, request)).ToList()
        };

        private static OrganizationHallDto MapHall(Hall hall, HttpRequest request) => new()
        {
            Id_hall = hall.Id_hall,
            Number_hall = hall.Number_hall,
            PhotoUrl = string.IsNullOrEmpty(hall.PhotoUrl)
                ? null
                : ImageStorageHelper.ToPublicUrl(request, hall.PhotoUrl),
            Parameters = hall.Parameters
        };

        private static OrganizationHallDto MapHallForClient(Hall hall) => new()
        {
            Id_hall = hall.Id_hall,
            Number_hall = hall.Number_hall,
            PhotoUrl = ImageStorageHelper.ToClientImagePath(hall.PhotoUrl),
            Parameters = hall.Parameters
        };
    }
}
