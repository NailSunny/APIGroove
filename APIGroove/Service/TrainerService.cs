using APIGroove.DataBaseContext;
using APIGroove.Helpers;
using APIGroove.Interfaces;
using APIGroove.Model;
using APIGroove.Requests;
using Microsoft.EntityFrameworkCore;

namespace APIGroove.Service
{
    public class TrainerService : ITrainerService
    {
        private readonly ApplicationDbContext _context;
        private readonly IPasswordHasher _passwordHasher;

        public TrainerService(ApplicationDbContext context, IPasswordHasher passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        private IQueryable<User> TrainersQuery =>
            _context.Users.Where(u => u.Role == "Trainer");

        public async Task<List<TrainerDto>> GetAllTrainersAsync(string? search = null)
        {
            IQueryable<User> query = TrainersQuery
                .Include(u => u.TrainerTypeClasses)
                .ThenInclude(tt => tt.Type);

            if (!string.IsNullOrWhiteSpace(search))
            {
                var term = search.Trim().ToLower();
                query = query.Where(u =>
                    (u.Familia_user != null && u.Familia_user.ToLower().Contains(term)) ||
                    (u.Name_user != null && u.Name_user.ToLower().Contains(term)) ||
                    (u.Patronymic != null && u.Patronymic.ToLower().Contains(term)));
            }

            var trainers = await query
                .OrderBy(u => u.Familia_user)
                .ThenBy(u => u.Name_user)
                .ToListAsync();

            return trainers.Select(MapToDto).ToList();
        }

        public async Task<TrainerDto?> GetTrainerByIdAsync(int id)
        {
            var user = await TrainersQuery
                .Include(u => u.TrainerTypeClasses)
                .ThenInclude(tt => tt.Type)
                .FirstOrDefaultAsync(u => u.Id_user == id);
            return user == null ? null : MapToDto(user);
        }

        public async Task<TrainerDto?> CreateAsync(CreateTrainerDto dto)
        {
            var email = dto.Email.Trim();
            if (!IsValidEmail(email))
                return null;

            if (await _context.Users.AnyAsync(u => u.Email == email))
                return null;

            var user = new User
            {
                Name_user = dto.NameTrainer,
                Familia_user = dto.FamiliaTrainer,
                Patronymic = dto.Patronymic,
                DateOfBirth = dto.DateOfBirth,
                Information = dto.Information,
                Photo = dto.Photo,
                Email = email,
                Password = _passwordHasher.Hash(dto.Password),
                Phone = dto.Phone,
                Balance = 0,
                Role = "Trainer"
            };
            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            if (dto.TypeClassIds != null)
                await SetTrainerTypeClassesAsync(user.Id_user, dto.TypeClassIds);

            return await GetTrainerByIdAsync(user.Id_user);
        }

        public async Task<TrainerDto?> UpdateAsync(int id, UpdateTrainerDto dto)
        {
            var user = await TrainersQuery.FirstOrDefaultAsync(u => u.Id_user == id);
            if (user == null) return null;

            user.Name_user = dto.NameTrainer.Trim();
            user.Familia_user = dto.FamiliaTrainer.Trim();
            user.Patronymic = dto.Patronymic.Trim();
            if (dto.DateOfBirth.HasValue) user.DateOfBirth = dto.DateOfBirth.Value;
            user.Information = dto.Information;
            if (dto.Photo != null) user.Photo = dto.Photo;

            if (!string.IsNullOrWhiteSpace(dto.Email))
            {
                var email = dto.Email.Trim();
                if (!IsValidEmail(email))
                    return null;
                if (!string.Equals(user.Email, email, StringComparison.OrdinalIgnoreCase) &&
                    await _context.Users.AnyAsync(u => u.Email == email && u.Id_user != user.Id_user))
                    return null;
                user.Email = email;
            }

            if (!string.IsNullOrWhiteSpace(dto.Password))
                user.Password = _passwordHasher.Hash(dto.Password);

            user.Phone = string.IsNullOrWhiteSpace(dto.Phone) ? null : dto.Phone.Trim();

            await _context.SaveChangesAsync();

            if (dto.TypeClassIds != null)
                await SetTrainerTypeClassesAsync(id, dto.TypeClassIds);

            return await GetTrainerByIdAsync(id);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var user = await TrainersQuery.FirstOrDefaultAsync(u => u.Id_user == id);
            if (user == null) return false;

            var groupClassIds = await _context.GroupClasses
                .Where(g => g.Id_user == id)
                .Select(g => g.Id_group_class)
                .ToListAsync();

            if (groupClassIds.Count > 0)
            {
                var registries = await _context.RegistryLists
                    .Where(r => groupClassIds.Contains(r.Id_class))
                    .ToListAsync();
                _context.RegistryLists.RemoveRange(registries);
            }

            var groupClasses = await _context.GroupClasses
                .Where(g => g.Id_user == id)
                .ToListAsync();
            _context.GroupClasses.RemoveRange(groupClasses);

            var persClasses = await _context.PersClasses
                .Where(p => p.Id_user_trainer == id)
                .ToListAsync();
            _context.PersClasses.RemoveRange(persClasses);

            var trainerTypes = await _context.TrainerTypeClasses
                .Where(tt => tt.Id_user == id)
                .ToListAsync();
            _context.TrainerTypeClasses.RemoveRange(trainerTypes);

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<TrainerProfileDto?> GetMyProfileAsync(int userId)
        {
            var user = await TrainersQuery.FirstOrDefaultAsync(u => u.Id_user == userId);
            return user == null ? null : MapProfileDto(user);
        }

        public async Task<TrainerProfileDto?> UpdateMyProfileAsync(int userId, UpdateTrainerProfileDto dto)
        {
            var user = await TrainersQuery.FirstOrDefaultAsync(u => u.Id_user == userId);
            if (user == null) return null;

            if (!string.IsNullOrWhiteSpace(dto.Name_trainer)) user.Name_user = dto.Name_trainer;
            if (!string.IsNullOrWhiteSpace(dto.Familia_trainer)) user.Familia_user = dto.Familia_trainer;
            if (dto.Patronymic != null) user.Patronymic = dto.Patronymic;
            if (dto.DateOfBirth.HasValue) user.DateOfBirth = dto.DateOfBirth;
            if (dto.Information != null) user.Information = dto.Information;
            if (dto.Photo != null) user.Photo = dto.Photo;
            if (!string.IsNullOrWhiteSpace(dto.Phone)) user.Phone = dto.Phone;

            await _context.SaveChangesAsync();
            return MapProfileDto(user);
        }

        private static bool IsValidEmail(string email)
        {
            if (string.IsNullOrWhiteSpace(email)) return false;
            try
            {
                var trimmed = email.Trim();
                var addr = new System.Net.Mail.MailAddress(trimmed);
                return string.Equals(addr.Address, trimmed, StringComparison.OrdinalIgnoreCase)
                       && trimmed.Contains('@')
                       && trimmed.IndexOf('.') > trimmed.IndexOf('@');
            }
            catch
            {
                return false;
            }
        }

        private static TrainerDto MapToDto(User u) => new()
        {
            Id_trainer = u.Id_user,
            Name_trainer = u.Name_user,
            Familia_trainer = u.Familia_user,
            Patronymic = u.Patronymic,
            DateOfBirth = u.DateOfBirth,
            FullName = BuildFullName(u.Familia_user, u.Name_user, u.Patronymic),
            Photo = u.Photo,
            Information = u.Information,
            TypeClassIds = u.TrainerTypeClasses?.Select(tt => tt.Id_type).ToList() ?? new List<int>(),
            DirectionNames = u.TrainerTypeClasses?
                .Select(tt => tt.Type?.Name_type)
                .Where(n => !string.IsNullOrWhiteSpace(n))
                .Select(n => n!)
                .ToList() ?? new List<string>(),
            Email = u.Email,
            Phone = u.Phone
        };

        private async Task SetTrainerTypeClassesAsync(int trainerUserId, List<int> typeClassIds)
        {
            var existing = await _context.TrainerTypeClasses
                .Where(tt => tt.Id_user == trainerUserId)
                .ToListAsync();
            if (existing.Count > 0)
                _context.TrainerTypeClasses.RemoveRange(existing);

            if (typeClassIds.Count == 0)
            {
                await _context.SaveChangesAsync();
                return;
            }

            var validIds = await _context.TypeClasses
                .Where(tc => typeClassIds.Contains(tc.Id_type))
                .Select(tc => tc.Id_type)
                .ToListAsync();

            foreach (var typeId in validIds.Distinct())
            {
                _context.TrainerTypeClasses.Add(new TrainerTypeClass
                {
                    Id_user = trainerUserId,
                    Id_type = typeId
                });
            }

            await _context.SaveChangesAsync();
        }

        private static string BuildFullName(string? familia, string? name, string? patronymic)
        {
            return string.Join(" ", new[] { familia, name, patronymic }.Where(s => !string.IsNullOrWhiteSpace(s)));
        }

        private static TrainerProfileDto MapProfileDto(User user) => new()
        {
            Id_trainer = user.Id_user,
            Name_trainer = user.Name_user ?? "",
            Familia_trainer = user.Familia_user ?? "",
            Patronymic = user.Patronymic,
            DateOfBirth = user.DateOfBirth,
            Phone = user.Phone,
            Email = user.Email,
            Photo = user.Photo,
            Information = user.Information
        };
    }
}
