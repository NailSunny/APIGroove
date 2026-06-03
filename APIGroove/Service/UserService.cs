using APIGroove.DataBaseContext;
using APIGroove.Interfaces;
using APIGroove.Requests;

namespace APIGroove.Service
{
    public class UserService : IUserService
    {
        private readonly ApplicationDbContext _context;

        public UserService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<UserDto?> GetUserByIdAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return null;

            return new UserDto
            {
                Id_user = user.Id_user,
                Name_user = user.Name_user,
                Familia_user = user.Familia_user,
                Patronymic = user.Patronymic,
                Email = user.Email,
                Phone = user.Phone,
                Photo = user.Photo,
                Balance = user.Balance,
                Role = user.Role,
                TrainerId = user.Role == "Trainer" ? user.Id_user : null
            };
        }

        public async Task<bool> UpdateProfileAsync(int id, UpdateProfileDto dto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return false;

            if (!string.IsNullOrWhiteSpace(dto.Name_user) && dto.Name_user != "string")
                user.Name_user = dto.Name_user;

            if (!string.IsNullOrWhiteSpace(dto.Familia_user) && dto.Familia_user != "string")
                user.Familia_user = dto.Familia_user;

            if (dto.Patronymic != null)
                user.Patronymic = dto.Patronymic.Trim();

            if (!string.IsNullOrWhiteSpace(dto.Email) && dto.Email != "string")
                user.Email = dto.Email;

            if (!string.IsNullOrWhiteSpace(dto.Phone) && dto.Phone != "string")
                user.Phone = dto.Phone;

            if (!string.IsNullOrWhiteSpace(dto.Photo) && dto.Photo != "string")
                user.Photo = dto.Photo;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> UpdatePhotoAsync(int id, string photoUrl)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null) return false;

            user.Photo = photoUrl;
            await _context.SaveChangesAsync();
            return true;
        }
    }

}
