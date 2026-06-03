using APIGroove.DataBaseContext;
using APIGroove.Interfaces;
using APIGroove.Model;
using APIGroove.Requests;
using Microsoft.EntityFrameworkCore;

namespace APIGroove.Service
{
    public class HallService : IHallService
    {
        private readonly ApplicationDbContext _context;

        public HallService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<HallDto>> GetAllAsync()
        {
            return await _context.Halls
                .OrderBy(h => h.Number_hall)
                .Select(h => MapToDto(h))
                .ToListAsync();
        }

        public async Task<HallDto?> GetByIdAsync(int id)
        {
            var hall = await _context.Halls.FindAsync(id);
            return hall == null ? null : MapToDto(hall);
        }

        public async Task<HallDto?> CreateAsync(CreateHallDto dto)
        {
            var hall = new Hall
            {
                Number_hall = dto.Number_hall,
                Is_Rentable = dto.Is_Rentable,
                Parameters = dto.Parameters
            };
            _context.Halls.Add(hall);
            await _context.SaveChangesAsync();
            return MapToDto(hall);
        }

        public async Task<HallDto?> UpdateAsync(int id, UpdateHallDto dto)
        {
            var hall = await _context.Halls.FindAsync(id);
            if (hall == null) return null;

            if (!string.IsNullOrWhiteSpace(dto.Number_hall)) hall.Number_hall = dto.Number_hall;
            if (dto.Is_Rentable.HasValue) hall.Is_Rentable = dto.Is_Rentable.Value;
            if (dto.Parameters != null) hall.Parameters = string.IsNullOrWhiteSpace(dto.Parameters) ? null : dto.Parameters.Trim();

            await _context.SaveChangesAsync();
            return MapToDto(hall);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var hall = await _context.Halls.FindAsync(id);
            if (hall == null) return false;

            _context.Halls.Remove(hall);
            await _context.SaveChangesAsync();
            return true;
        }

        private static HallDto MapToDto(Hall hall) => new()
        {
            Id_hall = hall.Id_hall,
            Number_hall = hall.Number_hall,
            Is_Rentable = hall.Is_Rentable,
            PhotoUrl = hall.PhotoUrl,
            Parameters = hall.Parameters
        };
    }
}
