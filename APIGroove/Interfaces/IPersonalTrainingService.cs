using APIGroove.Requests;

namespace APIGroove.Interfaces
{
    public interface IPersonalTrainingService
    {
        Task<string> RegisterPersonalTrainingAsync(RegisterPersClassRequest request);
    }
}
