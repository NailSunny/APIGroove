using APIGroove.Requests;

namespace APIGroove.Interfaces
{
    public interface IVisitLogService
    {
        Task<List<VisitLogDto>> GetUserVisitLogAsync(int userId);
    }
}
