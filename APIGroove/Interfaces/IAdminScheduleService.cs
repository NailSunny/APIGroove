using APIGroove.Requests;

namespace APIGroove.Interfaces
{
    public interface IAdminScheduleService
    {
        Task<List<AdminGroupClassDto>> GetGroupClassesByDateAsync(DateTime date);
        Task<List<AdminPersonalClassDto>> GetPersonalClassesByDateAsync(DateTime date);
        Task<List<ClassRegistrationDto>> GetGroupRegistrationsAsync(int groupClassId);
        Task<bool> MarkGroupAttendanceAsync(int registryId, string attendance);
        Task<bool> MarkPersonalAttendanceAsync(int persClassId, string attendance);
    }
}
