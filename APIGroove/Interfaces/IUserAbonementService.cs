using APIGroove.Requests;

namespace APIGroove.Interfaces
{
    public interface IUserAbonementService
    {
        Task<List<UserAbonementDto>> GetUserAbonementsAsync(int userId);
    }
}
