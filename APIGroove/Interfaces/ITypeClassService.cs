using APIGroove.Requests;

namespace APIGroove.Interfaces
{
    public interface ITypeClassService
    {
        Task<List<TypeClassDto>> GetAllAsync();
        Task<TypeClassAdminDto?> GetByIdAsync(int id);
        Task<TypeClassAdminDto?> CreateAsync(CreateTypeClassDto dto);
        Task<TypeClassAdminDto?> UpdateAsync(int id, UpdateTypeClassDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
