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
            var classes = await _context.GroupClasses
                .Where(gc => gc.Id_trainer == trainerId && gc.DateTime_start.Date == date.Date)
                .ToListAsync();

            if (!classes.Any())
                throw new Exception("Тренер в этот день не проводит групповые занятия");

            var busyHours = classes
                .Select(gc => gc.DateTime_start.Hour)
                .Distinct()
                .ToHashSet();

            var result = new List<AvailableHourDto>();

            for (int hour = 9; hour < 23; hour++)
            {
                if (!busyHours.Contains(hour))
                {
                    result.Add(new AvailableHourDto
                    {
                        Hour = $"{hour}:00"
                    });
                }
            }

            return result;
        }
    }
}
