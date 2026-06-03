using APIGroove.DataBaseContext;
using APIGroove.Interfaces;
using APIGroove.Model;
using APIGroove.Requests;
using Microsoft.EntityFrameworkCore;

namespace APIGroove.Service
{
    public class AbonementService : IAbonementService
    {
        private readonly ApplicationDbContext _context;

        public AbonementService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<AbonementDto>> GetAllAbonementsAsync()
        {
            return await _context.Abonements
                .Where(a => !a.IsTrial)
                .Select(a => new AbonementDto
                {
                    Id = a.Id_abonement,
                    Name = a.Name_abonement,
                    Price = a.Price,
                    IsPrivate = a.Is_private
                })
                .ToListAsync();
        }

        public async Task<List<AbonementAdminDto>> GetAllAdminAsync()
        {
            return await _context.Abonements
                .OrderBy(a => a.Name_abonement)
                .Select(a => MapToAdminDto(a))
                .ToListAsync();
        }

        public async Task<AbonementAdminDto?> GetByIdAdminAsync(int id)
        {
            var abonement = await _context.Abonements.FindAsync(id);
            return abonement == null ? null : MapToAdminDto(abonement);
        }

        public async Task<AbonementAdminDto?> CreateAsync(CreateAbonementDto dto)
        {
            var abonement = new Abonement
            {
                Name_abonement = dto.Name_abonement,
                Id_type = dto.Id_type,
                Is_private = dto.Is_private,
                Duration = dto.Duration,
                Price = dto.Price,
                Photo = dto.Photo,
                Kol_classes = dto.Kol_classes,
                IsTrial = dto.Is_trial
            };
            _context.Abonements.Add(abonement);
            await _context.SaveChangesAsync();
            return MapToAdminDto(abonement);
        }

        public async Task<AbonementAdminDto?> UpdateAsync(int id, UpdateAbonementDto dto)
        {
            var abonement = await _context.Abonements.FindAsync(id);
            if (abonement == null) return null;

            if (!string.IsNullOrWhiteSpace(dto.Name_abonement)) abonement.Name_abonement = dto.Name_abonement;
            if (dto.UniversalDirection == true)
                abonement.Id_type = null;
            else if (dto.Id_type.HasValue)
                abonement.Id_type = dto.Id_type;
            if (dto.Is_private.HasValue) abonement.Is_private = dto.Is_private.Value;
            if (dto.Duration != null) abonement.Duration = dto.Duration;
            if (dto.Price.HasValue) abonement.Price = dto.Price.Value;
            if (dto.Photo != null) abonement.Photo = dto.Photo;
            if (dto.Kol_classes.HasValue) abonement.Kol_classes = dto.Kol_classes.Value;

            await _context.SaveChangesAsync();
            return MapToAdminDto(abonement);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var abonement = await _context.Abonements.FindAsync(id);
            if (abonement == null) return false;

            _context.Abonements.Remove(abonement);
            await _context.SaveChangesAsync();
            return true;
        }

        private static AbonementAdminDto MapToAdminDto(Abonement a) => new()
        {
            Id_abonement = a.Id_abonement,
            Name_abonement = a.Name_abonement,
            Id_type = a.Id_type,
            Is_private = a.Is_private,
            Duration = a.Duration,
            Price = a.Price,
            Photo = a.Photo,
            Kol_classes = a.Kol_classes,
            Is_trial = a.IsTrial
        };
    }
}
