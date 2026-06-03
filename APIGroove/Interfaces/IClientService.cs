using APIGroove.Requests;

namespace APIGroove.Interfaces
{
    public interface IClientService
    {
        Task<List<ClientDto>> GetAllAsync(string? search = null);
        Task<ClientDto?> GetByIdAsync(int id);
        Task<ClientDto?> CreateAsync(CreateClientDto dto);
        Task<ClientDto?> UpdateAsync(int id, UpdateClientDto dto);
        Task<bool> DeleteAsync(int id);
    }
}
