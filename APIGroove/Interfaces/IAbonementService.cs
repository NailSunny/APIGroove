using APIGroove.Requests;

namespace APIGroove.Interfaces
{
    public interface IAbonementService
    {
        Task<List<AbonementDto>> GetAllAbonementsAsync();
    }
}
