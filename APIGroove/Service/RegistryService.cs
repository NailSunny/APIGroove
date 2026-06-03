using APIGroove.DataBaseContext;
using APIGroove.Interfaces;
using APIGroove.Model;
using APIGroove.Requests;
using Microsoft.EntityFrameworkCore;

namespace APIGroove.Service
{
    public class RegistryService : IRegistryService
    {
        private readonly ApplicationDbContext _context;

        public RegistryService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<RegistryRecordDto>> GetUserRegistryAsync(int userId)
        {
            var registryList = await _context.RegistryLists
                .Where(r => r.Id_user == userId && r.Status == RegistryListStatus.Active)
                .ToListAsync();

            var activeIds = registryList.Select(r => r.Id_active).ToList();
            var activeAbonements = await _context.ActiveAbonements
                .Include(a => a.Abonement)
                .Where(a => activeIds.Contains(a.Id_active))
                .ToListAsync();

            var groupClasses = await _context.GroupClasses.ToListAsync();
            var persClasses = await _context.PersClasses.Where(p => p.Id_user == userId).ToListAsync();
            var halls = await _context.Halls.ToListAsync();

            var result = new List<RegistryRecordDto>();

            foreach (var reg in registryList)
            {
                var abonement = activeAbonements.FirstOrDefault(a => a.Id_active == reg.Id_active);

                var groupClass = groupClasses.FirstOrDefault(g => g.Id_group_class == reg.Id_class);
                if (groupClass != null)
                {
                    var hall = halls.FirstOrDefault(h => h.Id_hall == groupClass.Id_hall);
                    result.Add(new RegistryRecordDto
                    {
                        IdRegistry = reg.Id_registry,
                        ClassType = "Групповое",
                        StartDateTime = groupClass.DateTime_start,
                        Duration = groupClass.Duration,
                        EndDateTime = groupClass.DateTime_start.AddMinutes(groupClass.Duration),
                        HallNumber = hall?.Number_hall?.Trim() ?? "Неизвестно",
                        AbonementName = abonement?.Abonement?.Name_abonement ?? "Неизвестно",
                        Status = groupClass.DateTime_start > DateTime.Now ? "Предстоящее" : "Прошедшее"
                    });
                    continue;
                }

                var persClass = persClasses.FirstOrDefault(p => p.Id_pers_class == reg.Id_class);
                if (persClass != null)
                {
                    var hall = halls.FirstOrDefault(h => h.Id_hall == persClass.Id_hall);
                    result.Add(new RegistryRecordDto
                    {
                        IdRegistry = reg.Id_registry,
                        ClassType = "Персональное",
                        StartDateTime = persClass.Date_pers_class,
                        Duration = 60,
                        EndDateTime = persClass.Date_pers_class.AddMinutes(60),
                        HallNumber = hall?.Number_hall?.Trim() ?? "Неизвестно",
                        AbonementName = abonement?.Abonement?.Name_abonement ?? "Неизвестно",
                        Status = persClass.Date_pers_class > DateTime.Now ? "Предстоящее" : "Прошедшее"
                    });
                }
            }

            return result;
        }

        public async Task<List<RegistryRecordDto>> GetUserRegistryForPeriodAsync(int userId, DateTime from, DateTime to)
        {
            var all = await GetUserRegistryAsync(userId);
            return all.Where(r => r.StartDateTime >= from && r.StartDateTime < to).ToList();
        }

        public async Task<bool> CancelRegistryAsync(int registryId, int userId)
        {
            var registry = await _context.RegistryLists
                .FirstOrDefaultAsync(r =>
                    r.Id_registry == registryId &&
                    r.Id_user == userId &&
                    r.Status == RegistryListStatus.Active);

            if (registry == null) return false;

            var groupClass = await _context.GroupClasses
                .FirstOrDefaultAsync(g => g.Id_group_class == registry.Id_class);

            if (groupClass == null)
            {
                var persClass = await _context.PersClasses
                    .FirstOrDefaultAsync(p => p.Id_pers_class == registry.Id_class);
                if (persClass == null) return false;

                if (persClass.Date_pers_class <= DateTime.Now.AddHours(24))
                    return false;
            }
            else if (groupClass.DateTime_start <= DateTime.Now)
            {
                return false;
            }

            var abonement = await _context.ActiveAbonements
                .FirstOrDefaultAsync(a => a.Id_active == registry.Id_active);
            if (abonement != null)
            {
                abonement.Ostatok += 1;
                if (abonement.Date_end < DateTime.Now.Date)
                    abonement.Date_end = DateTime.Now.Date.AddMonths(1);
            }

            registry.Status = RegistryListStatus.Cancelled;
            registry.Date_cancelled = DateTime.Now;
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
