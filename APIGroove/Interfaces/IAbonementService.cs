using APIGroove.Requests;

namespace APIGroove.Interfaces
{
    public interface IAbonementService
    {
        Task<List<AbonementDto>> GetAllAbonementsAsync();
        Task<List<AbonementAdminDto>> GetAllAdminAsync();
        Task<AbonementAdminDto?> GetByIdAdminAsync(int id);
        Task<AbonementAdminDto?> CreateAsync(CreateAbonementDto dto);
        Task<AbonementAdminDto?> UpdateAsync(int id, UpdateAbonementDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
