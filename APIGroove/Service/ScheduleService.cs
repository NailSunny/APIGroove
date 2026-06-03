using APIGroove.DataBaseContext;
using APIGroove.Interfaces;
using APIGroove.Model;
using APIGroove.Requests;
using Microsoft.EntityFrameworkCore;
using System;

namespace APIGroove.Service
{
    public class ScheduleService : IScheduleService
    {
        private readonly ApplicationDbContext _context;
        private readonly ITypeClassService _typeClassService;

        public ScheduleService(ApplicationDbContext context, ITypeClassService typeClassService)
        {
            _context = context;
            _typeClassService = typeClassService;
        }

        public async Task<List<TypeClassDto>> GetAllTypeClassesAsync()
        {
            return await _typeClassService.GetAllAsync();
        }

        public async Task<List<GroupClassScheduleDto>> GetScheduleByDateAsync(DateTime date, int? typeId = null)
        {
            var query = _context.GroupClasses
                .Include(gc => gc.Hall)
                .Include(gc => gc.TrainerUser)
                .Include(gc => gc.Type)
                .Where(gc => gc.DateTime_start.Date == date.Date
                    && gc.Status == ScheduleStatus.Published);

            if (typeId.HasValue)
            {
                query = query.Where(gc => gc.Id_type == typeId.Value);
            }

            var classes = await query
                .OrderBy(gc => gc.DateTime_start)
                .ToListAsync();

            var result = new List<GroupClassScheduleDto>();
            foreach (var gc in classes)
            {
                var registered = await _context.RegistryLists.CountAsync(r =>
                    r.Id_class == gc.Id_group_class && r.Status == RegistryListStatus.Active);
                result.Add(new GroupClassScheduleDto
                {
                    Id = gc.Id_group_class,
                    Time = gc.DateTime_start.TimeOfDay,
                    HallNumber = gc.Hall!.Number_hall.Trim(),
                    Duration = gc.Duration,
                    TrainerName = gc.TrainerUser!.Name_user ?? "",
                    TrainerSurname = gc.TrainerUser!.Familia_user ?? "",
                    Direction = gc.Type != null ? gc.Type.Name_type ?? "" : "",
                    RegisteredCount = registered,
                    MaxCapacity = gc.Max_capacity
                });
            }

            return result;
        }

        public async Task<bool> TrainerBelongsToUserAsync(int trainerId, int userId)
        {
            return await _context.Users.AnyAsync(u =>
                u.Id_user == userId && u.Id_user == trainerId && u.Role == "Trainer");
        }

        public async Task<List<TrainerGroupLessonDto>> GetTrainerGroupScheduleAsync(int trainerId, DateTime date)
        {
            var classes = await _context.GroupClasses
                .Include(gc => gc.Type)
                .Include(gc => gc.Hall)
                .Where(gc => gc.Id_user == trainerId && gc.DateTime_start.Date == date.Date)
                .OrderBy(gc => gc.DateTime_start)
                .ToListAsync();

            var result = new List<TrainerGroupLessonDto>();
            foreach (var gc in classes)
            {
                var registered = await _context.RegistryLists.CountAsync(r =>
                    r.Id_class == gc.Id_group_class && r.Status == RegistryListStatus.Active);
                result.Add(new TrainerGroupLessonDto
                {
                    Id = gc.Id_group_class,
                    Direction = gc.Type?.Name_type ?? "",
                    Time = gc.DateTime_start.ToString("HH:mm"),
                    Duration = gc.Duration > 0 ? gc.Duration : 60,
                    Hall = gc.Hall?.Number_hall?.Trim() ?? "",
                    RegisteredCount = registered,
                    MaxCapacity = gc.Max_capacity
                });
            }
            return result;
        }

        public async Task<List<TrainerPersonalLessonDto>> GetTrainerPersonalScheduleAsync(int trainerId, DateTime date)
        {
            var classes = await _context.PersClasses
                .Include(p => p.User)
                .Include(p => p.Hall)
                .Where(p => p.Id_user_trainer == trainerId && p.Date_pers_class.Date == date.Date)
                .OrderBy(p => p.Date_pers_class)
                .ToListAsync();

            return classes.Select(pc => new TrainerPersonalLessonDto
            {
                Id = pc.Id_pers_class,
                ClientShortName = BuildClientShortName(pc.User?.Familia_user, pc.User?.Name_user, pc.User?.Patronymic),
                Direction = "Персональное",
                Time = pc.Date_pers_class.ToString("HH:mm"),
                Duration = pc.Duration > 0 ? pc.Duration : 60,
                Hall = pc.Hall?.Number_hall?.Trim() ?? ""
            }).ToList();
        }

        private static string BuildClientShortName(string? familia, string? name, string? patronymic)
        {
            if (string.IsNullOrWhiteSpace(familia)) return "";
            var initial = string.IsNullOrWhiteSpace(name) ? "" : $" {name[0]}.";
            var patronymicInitial = string.IsNullOrWhiteSpace(patronymic) ? "" : $"{patronymic[0]}.";
            return $"{familia}{initial}{patronymicInitial}".Trim();
        }
    }
}
