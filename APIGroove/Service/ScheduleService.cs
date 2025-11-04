using APIGroove.DataBaseContext;
using APIGroove.Interfaces;
using APIGroove.Requests;
using Microsoft.EntityFrameworkCore;
using System;

namespace APIGroove.Service
{
    public class ScheduleService : IScheduleService
    {
        private readonly ApplicationDbContext _context;

        public ScheduleService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<TypeClassDto>> GetAllTypeClassesAsync()
        {
            return await _context.TypeClasses
                .Select(tc => new TypeClassDto
                {
                    Id = tc.Id_type,
                    Name = tc.Name_type
                })
                .ToListAsync();
        }

        public async Task<List<GroupClassScheduleDto>> GetScheduleByDateAsync(DateTime date, int? typeId = null)
        {
            var query = _context.GroupClasses
                .Include(gc => gc.Hall)
                .Include(gc => gc.Trainer)
                .Where(gc => gc.DateTime_start.Date == date.Date);

            if (typeId.HasValue)
            {
                query = query.Where(gc => gc.Id_type == typeId.Value);
            }

            return await query
                .Select(gc => new GroupClassScheduleDto
                {
                    Id = gc.Id_group_class,
                    Time = gc.DateTime_start.TimeOfDay,
                    HallNumber = gc.Hall.Number_hall.Trim(),
                    Duration = gc.Duration,
                    TrainerName = gc.Trainer.Name_trainer,
                    TrainerSurname = gc.Trainer.Familia_trainer
                })
                .ToListAsync();
        }
    }
}
