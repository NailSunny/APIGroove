using APIGroove.Requests;

namespace APIGroove.Interfaces
{
    public interface IScheduleService
    {
        Task<List<TypeClassDto>> GetAllTypeClassesAsync();
        Task<List<GroupClassScheduleDto>> GetScheduleByDateAsync(DateTime date, int? typeId = null);
    }
}
