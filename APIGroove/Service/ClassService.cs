using APIGroove.DataBaseContext;
using APIGroove.Interfaces;
using APIGroove.Model;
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
                    Id_trainer = gc.Id_user,
                    DateTime_start = gc.DateTime_start,
                    Duration = gc.Duration,
                    Id_hall = gc.Id_hall
                })
                .ToListAsync();
        }

        public async Task<List<AvailableHourDto>> GetTrainerAvailableHoursAsync(int trainerId, DateTime date)
        {
            var dateOnly = date.Date;

            var openSlots = await _context.PersClasses
                .Include(pc => pc.Type)
                .Include(pc => pc.Hall)
                .Where(pc =>
                    pc.Id_user_trainer == trainerId &&
                    pc.Date_pers_class.Date == dateOnly &&
                    pc.Status == ScheduleStatus.Published &&
                    pc.Id_user == null)
                .OrderBy(pc => pc.Date_pers_class)
                .ToListAsync();

            var hallBooked = await _context.PersClasses
                .Where(p => p.Date_pers_class.Date == dateOnly && p.Id_user != null)
                .ToListAsync();

            openSlots = openSlots
                .Where(pc => !IsHallBookedByAnotherClient(pc, hallBooked))
                .ToList();

            return openSlots
                .Select(pc => new AvailableHourDto
                {
                    Hour = pc.Date_pers_class.ToString("HH:mm"),
                    PersClassId = pc.Id_pers_class,
                    Direction = pc.Type?.Name_type ?? "",
                    Hall = pc.Hall?.Number_hall?.Trim() ?? ""
                })
                .ToList();
        }

        private static bool IsHallBookedByAnotherClient(PersClass slot, List<PersClass> hallBooked)
        {
            var start = slot.Date_pers_class;
            var end = start.AddMinutes(slot.Duration > 0 ? slot.Duration : 60);

            return hallBooked.Any(p =>
                p.Id_pers_class != slot.Id_pers_class &&
                p.Id_hall == slot.Id_hall &&
                p.Date_pers_class < end &&
                p.Date_pers_class.AddMinutes(p.Duration > 0 ? p.Duration : 60) > start);
        }
    }
}
