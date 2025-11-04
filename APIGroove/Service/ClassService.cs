using APIGroove.DataBaseContext;
using APIGroove.Interfaces;
using APIGroove.Requests;
using Microsoft.EntityFrameworkCore;

namespace APIGroove.Service
{
    public class ClassService : IClassService
    {
        private readonly ApplicationDbContext _context;

        public ClassService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<GroupClassDto>> GetAllGroupClassesAsync()
        {
            return await _context.GroupClasses
                .Select(gc => new GroupClassDto
                {
                    Id_group_class = gc.Id_group_class,
                    Id_type = gc.Id_type,
                    Id_trainer = gc.Id_trainer,
                    DateTime_start = gc.DateTime_start,
                    Duration = gc.Duration,
                    Id_hall = gc.Id_hall
                })
                .ToListAsync();
        }

        public async Task<List<AvailableHourDto>> GetTrainerAvailableHoursAsync(int trainerId, DateTime date)
        {
            var dateOnly = date.Date;

            // Получаем ВСЕ групповые занятия в этот день (в зале по умолчанию)
            var groupClasses = await _context.GroupClasses
                .Where(gc => gc.DateTime_start.Date == dateOnly)
                .ToListAsync();

            // Получаем ВСЕ персональные занятия в этот день
            var persClasses = await _context.PersClasses
                .Where(pc => pc.Date_pers_class.Date == dateOnly)
                .ToListAsync();

            // Собираем занятые часы
            var busyHours = new HashSet<int>();

            foreach (var gc in groupClasses)
            {
                var startHour = gc.DateTime_start.Hour;
                var durationHours = (int)Math.Ceiling(gc.Duration / 60.0);
                for (int i = 0; i < durationHours; i++)
                {
                    busyHours.Add(startHour + i);
                }
            }

            foreach (var pc in persClasses)
            {
                var startHour = pc.Date_pers_class.Hour;
                busyHours.Add(startHour); // персональное занятие — 1 час
            }

            var availableHours = new List<AvailableHourDto>();

            for (int hour = 9; hour < 23; hour++) // рабочие часы
            {
                if (!busyHours.Contains(hour))
                {
                    availableHours.Add(new AvailableHourDto
                    {
                        Hour = $"{hour}:00"
                    });
                }
            }

            return availableHours;
        }

    }
}
