using APIGroove.DataBaseContext;
using APIGroove.Helpers;
using APIGroove.Interfaces;
using APIGroove.Model;
using APIGroove.Requests;
using Microsoft.EntityFrameworkCore;

namespace APIGroove.Service
{
    public class ClientService : IClientService
    {
        private readonly ApplicationDbContext _context;
        private readonly ITrialAbonementService _trialAbonementService;
        private readonly IPasswordHasher _passwordHasher;

        public ClientService(
            ApplicationDbContext context,
            ITrialAbonementService trialAbonementService,
            IPasswordHasher passwordHasher)
        {
            _context = context;
            _trialAbonementService = trialAbonementService;
            _passwordHasher = passwordHasher;
        }

        public async Task<List<ClientDto>> GetAllAsync(string? search = null)
        {
            var query = _context.Users.Where(u => u.Role == "Client");

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(u =>
                    (u.Familia_user != null && u.Familia_user.ToLower().Contains(term)) ||
                    (u.Name_user != null && u.Name_user.ToLower().Contains(term)) ||
                    (u.Patronymic != null && u.Patronymic.ToLower().Contains(term)));
            }

            var users = await query.OrderBy(u => u.Familia_user).ThenBy(u => u.Name_user).ToListAsync();
            return users.Select(MapToDto).ToList();
        }

        public async Task<ClientDto?> GetByIdAsync(int id)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id_user == id && u.Role == "Client");
            return user == null ? null : MapToDto(user);
        }

        public async Task<ClientDto?> CreateAsync(CreateClientDto dto)
        {
            if (await _context.Users.AnyAsync(u => u.Email == dto.Email))
                return null;

            var user = new User
            {
                Name_user = dto.Name_user,
                Familia_user = dto.Familia_user,
                Patronymic = dto.Patronymic,
                DateOfBirth = dto.DateOfBirth,
                Email = dto.Email,
                Phone = dto.Phone,
                Password = _passwordHasher.Hash(dto.Password),
                Balance = 0,
                Role = "Client"
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();
            await _trialAbonementService.GrantTrialToNewClientAsync(user.Id_user);
            return MapToDto(user);
        }

        public async Task<ClientDto?> UpdateAsync(int id, UpdateClientDto dto)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id_user == id && u.Role == "Client");
            if (user == null) return null;

            if (!string.IsNullOrWhiteSpace(dto.Name_user)) user.Name_user = dto.Name_user;
            if (!string.IsNullOrWhiteSpace(dto.Familia_user)) user.Familia_user = dto.Familia_user;
            if (dto.Patronymic != null) user.Patronymic = dto.Patronymic;
            if (dto.DateOfBirth.HasValue) user.DateOfBirth = dto.DateOfBirth;
            if (!string.IsNullOrWhiteSpace(dto.Email))
            {
                if (await _context.Users.AnyAsync(u => u.Email == dto.Email && u.Id_user != id))
                    return null;
                user.Email = dto.Email;
            }
            if (dto.Phone != null) user.Phone = dto.Phone;
            if (dto.Balance.HasValue) user.Balance = dto.Balance.Value;

            await _context.SaveChangesAsync();
            return MapToDto(user);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id_user == id && u.Role == "Client");
            if (user == null) return false;

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }

        private static ClientDto MapToDto(User user) => new()
        {
            Id = user.Id_user,
            Name_user = user.Name_user,
            Familia_user = user.Familia_user,
            Patronymic = user.Patronymic,
            DateOfBirth = user.DateOfBirth,
            FullName = BuildFullName(user.Familia_user, user.Name_user, user.Patronymic),
            Email = user.Email,
            Phone = user.Phone,
            Balance = user.Balance
        };

        private static string BuildFullName(string? familia, string? name, string? patronymic)
        {
            return string.Join(" ", new[] { familia, name, patronymic }.Where(s => !string.IsNullOrWhiteSpace(s)));
        }
    }
}
