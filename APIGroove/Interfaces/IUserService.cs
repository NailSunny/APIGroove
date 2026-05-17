using APIGroove.Requests;

namespace APIGroove.Interfaces
{
    public interface IUserService
    {
        Task<UserDto?> GetUserByIdAsync(int id);
        Task<bool> UpdateProfileAsync(int id, UpdateProfileDto dto);
        Task<bool> UpdatePhotoAsync(int id, string photoUrl);
    }
}
