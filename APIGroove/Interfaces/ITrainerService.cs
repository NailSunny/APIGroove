using APIGroove.Requests;

namespace APIGroove.Interfaces
{
    public interface ITrainerService
    {
        Task<List<TrainerDto>> GetAllTrainersAsync();
        Task<TrainerDto?> GetTrainerByIdAsync(int id);
    }
}
