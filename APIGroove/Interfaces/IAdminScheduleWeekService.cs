using APIGroove.Requests;

namespace APIGroove.Interfaces
{
    public interface IAdminScheduleWeekService
    {
        Task<AdminWeekScheduleDto> GetWeekAsync(DateTime weekStart, string type);
        Task<ScheduleValidationResultDto> ValidateWeekAsync(DateTime weekStart);
        Task<PublishScheduleResultDto> PublishWeekAsync(DateTime weekStart);
        Task<(bool Ok, string? Error, int? Id)> AdminCreateGroupAsync(AdminCreateGroupDraftDto dto);
        Task<(bool Ok, string? Error)> AdminUpdateGroupAsync(int id, AdminUpdateGroupDraftDto dto);
        Task<(bool Ok, string? Error)> AdminDeleteGroupAsync(int id);
        Task<(bool Ok, string? Error, int? Id)> AdminCreatePersonalAsync(AdminCreatePersonalDraftDto dto);
        Task<(bool Ok, string? Error)> AdminUpdatePersonalAsync(int id, AdminUpdatePersonalDraftDto dto);
        Task<(bool Ok, string? Error)> AdminDeletePersonalAsync(int id);
    }
}
