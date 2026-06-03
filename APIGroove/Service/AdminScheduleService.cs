using APIGroove.DataBaseContext;
using APIGroove.Interfaces;
using APIGroove.Model;
using APIGroove.Requests;
using Microsoft.EntityFrameworkCore;

namespace APIGroove.Service
{
    public class AdminScheduleService : IAdminScheduleService
    {
        private readonly ApplicationDbContext _context;

        public AdminScheduleService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<AdminGroupClassDto>> GetGroupClassesByDateAsync(DateTime date)
        {
            var classes = await _context.GroupClasses
                .Include(gc => gc.Type)
                .Include(gc => gc.TrainerUser)
                .Include(gc => gc.Hall)
                .Where(gc => gc.DateTime_start.Date == date.Date)
                .OrderBy(gc => gc.DateTime_start)
                .ToListAsync();

            var result = new List<AdminGroupClassDto>();
            foreach (var gc in classes)
            {
                await ApplyAutoAbsentGroupAsync(gc);
                var registered = await _context.RegistryLists.CountAsync(r =>
                    r.Id_class == gc.Id_group_class && r.Status == RegistryListStatus.Active);
                var free = Math.Max(0, gc.Max_capacity - registered);
                result.Add(new AdminGroupClassDto
                {
                    Id = gc.Id_group_class,
                    Direction = gc.Type?.Name_type ?? "",
                    Trainer = BuildName(gc.TrainerUser?.Familia_user, gc.TrainerUser?.Name_user, gc.TrainerUser?.Patronymic),
                    Hall = gc.Hall?.Number_hall ?? "",
                    Time = gc.DateTime_start.ToString("HH:mm"),
                    RegisteredCount = registered,
                    MaxCapacity = gc.Max_capacity,
                    Places = $"{free}/{gc.Max_capacity}"
                });
            }
            return result;
        }

        public async Task<List<AdminPersonalClassDto>> GetPersonalClassesByDateAsync(DateTime date)
        {
            var classes = await _context.PersClasses
                .Include(p => p.User)
                .Include(p => p.TrainerUser)
                .Include(p => p.Hall)
                .Where(p => p.Date_pers_class.Date == date.Date && p.Id_user != null)
                .OrderBy(p => p.Date_pers_class)
                .ToListAsync();

            var result = new List<AdminPersonalClassDto>();
            foreach (var pc in classes)
            {
                await ApplyAutoAbsentPersonalAsync(pc);
                var abonementName = await GetAbonementNameForPersonalAsync(pc);
                result.Add(new AdminPersonalClassDto
                {
                    Id = pc.Id_pers_class,
                    RegistryId = pc.Id_pers_class,
                    Client = BuildName(pc.User?.Familia_user, pc.User?.Name_user, pc.User?.Patronymic),
                    Trainer = BuildName(pc.TrainerUser?.Familia_user, pc.TrainerUser?.Name_user, pc.TrainerUser?.Patronymic),
                    Hall = pc.Hall?.Number_hall ?? "",
                    Time = pc.Date_pers_class.ToString("HH:mm"),
                    RegistryDate = pc.Date_pers_class.ToString("dd.MM.yyyy"),
                    Subscription = abonementName,
                    Attendance = pc.Attendance
                });
            }
            return result;
        }

        public async Task<List<ClassRegistrationDto>> GetGroupRegistrationsAsync(int groupClassId)
        {
            var gc = await _context.GroupClasses.FindAsync(groupClassId);
            if (gc == null) return new List<ClassRegistrationDto>();

            await ApplyAutoAbsentGroupAsync(gc);

            var list = await _context.RegistryLists
                .Where(r => r.Id_class == groupClassId && r.Status == RegistryListStatus.Active)
                .Include(r => r.User)
                .Include(r => r.ActiveAbonement)
                    .ThenInclude(a => a!.Abonement)
                .OrderBy(r => r.User!.Familia_user)
                .ToListAsync();

            return list.Select(r => new ClassRegistrationDto
            {
                RegistryId = r.Id_registry,
                UserId = r.Id_user,
                Client = BuildName(r.User?.Familia_user, r.User?.Name_user, r.User?.Patronymic),
                RegistryDate = r.Date_registry.ToString("dd.MM.yyyy"),
                Subscription = r.ActiveAbonement?.Abonement?.Name_abonement ?? "",
                Attendance = r.Attendance
            }).ToList();
        }

        public async Task<bool> MarkGroupAttendanceAsync(int registryId, string attendance)
        {
            var registry = await _context.RegistryLists.FindAsync(registryId);
            if (registry == null) return false;
            registry.Attendance = NormalizeAttendance(attendance);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> MarkPersonalAttendanceAsync(int persClassId, string attendance)
        {
            var pc = await _context.PersClasses.FindAsync(persClassId);
            if (pc == null) return false;
            pc.Attendance = NormalizeAttendance(attendance);
            await _context.SaveChangesAsync();
            return true;
        }

        private async Task ApplyAutoAbsentGroupAsync(GroupClass gc)
        {
            var duration = gc.Duration > 0 ? gc.Duration : 60;
            if (DateTime.Now <= gc.DateTime_start.AddMinutes(duration)) return;

            var pending = await _context.RegistryLists
                .Where(r =>
                    r.Id_class == gc.Id_group_class
                    && r.Status == RegistryListStatus.Active
                    && r.Attendance == "Pending")
                .ToListAsync();
            if (!pending.Any()) return;

            foreach (var r in pending) r.Attendance = "Absent";
            await _context.SaveChangesAsync();
        }

        private async Task ApplyAutoAbsentPersonalAsync(PersClass pc)
        {
            var duration = pc.Duration > 0 ? pc.Duration : 60;
            if (DateTime.Now <= pc.Date_pers_class.AddMinutes(duration)) return;

            if (pc.Attendance != "Pending") return;
            pc.Attendance = "Absent";
            await _context.SaveChangesAsync();
        }

        private async Task<string> GetAbonementNameForPersonalAsync(PersClass pc)
        {
            var active = await _context.ActiveAbonements
                .Include(a => a.Abonement)
                .Where(a => a.Id_user == pc.Id_user &&
                            pc.Date_pers_class >= a.Date_activation &&
                            pc.Date_pers_class <= a.Date_end)
                .OrderByDescending(a => a.Date_activation)
                .FirstOrDefaultAsync();
            return active?.Abonement?.Name_abonement ?? "—";
        }

        private static string NormalizeAttendance(string attendance)
        {
            return attendance switch
            {
                "Present" => "Present",
                "Absent" => "Absent",
                _ => "Present"
            };
        }

        private static string BuildName(string? familia, string? name, string? patronymic)
        {
            return string.Join(" ", new[] { familia, name, patronymic }.Where(s => !string.IsNullOrWhiteSpace(s)));
        }
    }
}
