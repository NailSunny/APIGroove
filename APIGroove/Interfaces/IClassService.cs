using APIGroove.Requests;

namespace APIGroove.Interfaces
{
    public interface IClassService
    {
        Task<List<GroupClassDto>> GetAllGroupClassesAsync();
        Task<List<AvailableHourDto>> GetTrainerAvailableHoursAsync(int trainerId, DateTime date);
    }
}
