using APIGroove.Requests;

namespace APIGroove.Interfaces
{
    public interface IArendaListService
    {
        Task<List<ArendaListDto>> GetUserArendasAsync(int userId);
        Task<List<ArendaListDto>> GetUserArendasByWeekAsync(int userId, DateTime weekStart, DateTime weekEnd);
        Task<bool> CancelArendaAsync(int arendaId, int userId);
    }
}
