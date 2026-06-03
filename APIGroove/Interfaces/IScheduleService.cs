using APIGroove.Requests;

namespace APIGroove.Interfaces
{
    public interface IScheduleService
    {
        Task<List<TypeClassDto>> GetAllTypeClassesAsync();
        Task<List<GroupClassScheduleDto>> GetScheduleByDateAsync(DateTime date, int? typeId = null);
        Task<List<TrainerGroupLessonDto>> GetTrainerGroupScheduleAsync(int trainerId, DateTime date);
        Task<List<TrainerPersonalLessonDto>> GetTrainerPersonalScheduleAsync(int trainerId, DateTime date);
        Task<bool> TrainerBelongsToUserAsync(int trainerId, int userId);
    }
}
