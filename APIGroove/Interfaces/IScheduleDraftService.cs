using APIGroove.Requests;

namespace APIGroove.Interfaces
{
    public interface IScheduleDraftService
    {
        WeekSlotTemplateDto GetWeekSlotTemplate(DateTime weekStart);
        Task<TrainerGroupSlotWeekDto> GetTrainerGroupSlotsWeekAsync(int trainerId, DateTime weekStart);
        Task<PersonalSlotsDayDto> GetTrainerPersonalSlotsDayAsync(int trainerId, DateTime day);
        Task<(bool Ok, string? Error, int? Id)> CreateGroupDraftAsync(CreateGroupDraftDto dto);
        Task<(bool Ok, string? Error)> DeleteGroupDraftAsync(int id, int trainerId);
        Task<(bool Ok, string? Error, int? Id)> CreatePersonalDraftAsync(CreatePersonalDraftDto dto);
        Task<(bool Ok, string? Error)> DeletePersonalDraftAsync(int id, int trainerId);
        Task<List<TypeClassDto>> GetTrainerDirectionsAsync(int trainerId);
        Task<bool> TrainerBelongsToUserAsync(int trainerId, int userId);
    }
}
