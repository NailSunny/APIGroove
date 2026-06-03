using APIGroove.Requests;

namespace APIGroove.Interfaces
{
    public interface IHallService
    {
        Task<List<HallDto>> GetAllAsync();
        Task<HallDto?> GetByIdAsync(int id);
        Task<HallDto?> CreateAsync(CreateHallDto dto);
        Task<HallDto?> UpdateAsync(int id, UpdateHallDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
