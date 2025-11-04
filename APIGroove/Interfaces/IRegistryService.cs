using APIGroove.Requests;

namespace APIGroove.Interfaces
{
    public interface IRegistryService
    {
        Task<List<RegistryRecordDto>> GetUserRegistryAsync(int userId);
        Task<List<RegistryRecordDto>> GetUserRegistryForPeriodAsync(int userId, DateTime from, DateTime to);
        Task<bool> CancelRegistryAsync(int registryId, int userId);
    }
}
