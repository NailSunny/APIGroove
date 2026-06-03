using APIGroove.Requests;

namespace APIGroove.Interfaces
{
    public interface ITrainerService
    {
        Task<List<TrainerDto>> GetAllTrainersAsync(string? search = null);
        Task<TrainerDto?> GetTrainerByIdAsync(int id);
        Task<TrainerDto?> CreateAsync(CreateTrainerDto dto);
        Task<TrainerDto?> UpdateAsync(int id, UpdateTrainerDto dto);
        Task<bool> DeleteAsync(int id);
        Task<TrainerProfileDto?> GetMyProfileAsync(int userId);
        Task<TrainerProfileDto?> UpdateMyProfileAsync(int userId, UpdateTrainerProfileDto dto);
    }
}
