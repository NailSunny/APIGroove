using APIGroove.Requests;

namespace APIGroove.Interfaces
{
    public interface IHallRentalService
    {
        Task<int> GetPersonalRentableHallIdAsync(int? hallId);
        Task<List<AvailableSlotDto>> GetAvailableSlotsAsync(DateTime date, int hallId);
        Task<CreateHallRentalResultDto> CreateRentalAsync(int userId, CreateHallRentalDto dto);
        Task<List<ClientHallRentalDto>> GetClientRentalsAsync(int userId);
        Task<bool> CancelClientRentalAsync(int rentalId, int userId, bool refundBalance = true);
        Task<List<AdminHallRentalDto>> GetAdminRentalsAsync(DateTime date, int? hallId);
        Task<bool> CancelRentalAsync(int id, bool refundBalance = true);
    }
}
