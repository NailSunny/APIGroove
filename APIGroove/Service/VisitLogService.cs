using APIGroove.DataBaseContext;
using APIGroove.Interfaces;
using APIGroove.Requests;
using APIGroove.Model;
using Microsoft.EntityFrameworkCore;
using System;

namespace APIGroove.Service
{
    public class VisitLogService : IVisitLogService
    {
        private readonly ApplicationDbContext _context;

        public VisitLogService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<VisitLogDto>> GetUserVisitLogAsync(int userId)
        {
            var logs = new List<VisitLogDto>();

            // Групповые занятия
            var groupLogs = await _context.RegistryLists
                .Where(r => r.Id_user == userId && r.Status == RegistryListStatus.Active)
                .Include(r => r.ActiveAbonement)
                    .ThenInclude(a => a.Abonement)
                .Include(r => r.Class)
                    .ThenInclude(g => g.Hall)
                .Include(r => r.Class)
                    .ThenInclude(g => g.Type)
                .Select(r => new VisitLogDto
                {
                    Date = r.Class.DateTime_start,
                    Duration = r.Class.Duration,
                    Hall = r.Class.Hall.Number_hall,
                    ClassType = r.Class.Type.Name_type,
                    ClassKind = "Групповое",
                    AbonementName = r.ActiveAbonement.Abonement.Name_abonement
                })
                .ToListAsync();

            logs.AddRange(groupLogs);

            // Персональные занятия
            var persLogs = await _context.PersClasses
                .Where(p => p.Id_user == userId)
                .Include(p => p.Hall)
                .Include(p => p.Type)
                .Select(p => new VisitLogDto
                {
                    Date = p.Date_pers_class,
                    Duration = 60, // Или заменить, если есть Duration
                    Hall = p.Hall.Number_hall,
                    ClassType = p.Type.Name_type,
                    ClassKind = "Персональное",
                    AbonementName = _context.ActiveAbonements
                        .Include(a => a.Abonement)
                        .Where(a => a.Id_user == userId && p.Date_pers_class >= a.Date_activation && p.Date_pers_class <= a.Date_end)
                        .OrderByDescending(a => a.Date_activation)
                        .Select(a => a.Abonement.Name_abonement)
                        .FirstOrDefault()
                })
                .ToListAsync();

            logs.AddRange(persLogs);

            return logs.OrderBy(l => l.Date).ToList();
        }
    }
}
