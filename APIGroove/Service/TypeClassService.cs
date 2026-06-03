using APIGroove.DataBaseContext;
using APIGroove.Interfaces;
using APIGroove.Model;
using APIGroove.Requests;
using Microsoft.EntityFrameworkCore;

namespace APIGroove.Service
{
    public class TypeClassService : ITypeClassService
    {
        private readonly ApplicationDbContext _context;

        public TypeClassService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<TypeClassDto>> GetAllAsync()
        {
            return await _context.TypeClasses
                .OrderBy(tc => tc.Name_type)
                .Select(tc => new TypeClassDto
                {
                    Id = tc.Id_type,
                    Name = tc.Name_type,
                    Description = tc.Discription
                })
                .ToListAsync();
        }

        public async Task<TypeClassAdminDto?> GetByIdAsync(int id)
        {
            var entity = await _context.TypeClasses.FindAsync(id);
            return entity == null ? null : MapToAdminDto(entity);
        }

        public async Task<TypeClassAdminDto?> CreateAsync(CreateTypeClassDto dto)
        {
            var entity = new TypeClass
            {
                Name_type = dto.Name_type,
                Discription = dto.Discription
            };
            _context.TypeClasses.Add(entity);
            await _context.SaveChangesAsync();
            return MapToAdminDto(entity);
        }

        public async Task<TypeClassAdminDto?> UpdateAsync(int id, UpdateTypeClassDto dto)
        {
            var entity = await _context.TypeClasses.FindAsync(id);
            if (entity == null) return null;

            if (!string.IsNullOrWhiteSpace(dto.Name_type)) entity.Name_type = dto.Name_type;
            if (dto.Discription != null) entity.Discription = dto.Discription;

            await _context.SaveChangesAsync();
            return MapToAdminDto(entity);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var entity = await _context.TypeClasses.FindAsync(id);
            if (entity == null) return false;

            _context.TypeClasses.Remove(entity);
            await _context.SaveChangesAsync();
            return true;
        }

        private static TypeClassAdminDto MapToAdminDto(TypeClass tc) => new()
        {
            Id_type = tc.Id_type,
            Name_type = tc.Name_type,
            Discription = tc.Discription
        };
    }
}
