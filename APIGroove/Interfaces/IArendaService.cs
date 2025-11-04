using APIGroove.Requests;

namespace APIGroove.Interfaces
{
    public interface IArendaService
    {
        Task<List<FreeHourDto>> GetAvailableHoursAsync(DateTime date);
        Task<int> RentHallAsync(ArendaRequestDto request);
    }
}
