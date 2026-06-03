using APIGroove.DataBaseContext;
using APIGroove.Interfaces;
using APIGroove.Model;
using APIGroove.Requests;
using Microsoft.EntityFrameworkCore;

namespace APIGroove.Service
{
    public class ArendaListService : IArendaListService
    {
        private readonly ApplicationDbContext _context;

        public ArendaListService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<ArendaListDto>> GetUserArendasAsync(int userId)
        {
            var list = await _context.ArendaHalls
                .Where(a => a.Id_user == userId)
                .Include(a => a.Hall)
                .OrderByDescending(a => a.Date_start)
                .ToListAsync();

            return list.Select(MapToDto).ToList();
        }

        public async Task<List<ArendaListDto>> GetUserArendasByWeekAsync(int userId, DateTime weekStart, DateTime weekEnd)
        {
            var end = weekEnd.Date.AddDays(1).AddTicks(-1);
            var list = await _context.ArendaHalls
                .Where(a => a.Id_user == userId && a.Date_start >= weekStart && a.Date_start <= end)
                .Include(a => a.Hall)
                .OrderByDescending(a => a.Date_start)
                .ToListAsync();

            return list.Select(MapToDto).ToList();
        }

        public async Task<bool> CancelArendaAsync(int arendaId, int userId)
        {
            var hallRental = new HallRentalService(_context);
            return await hallRental.CancelClientRentalAsync(arendaId, userId);
        }

        private static ArendaListDto MapToDto(ArendaHall a) => new()
        {
            IdArenda = a.Id_arenda,
            DateArenda = a.Date_arenda,
            StartTime = a.Date_start,
            EndTime = a.Date_end,
            DurationHours = a.Duration_hours > 0
                ? a.Duration_hours
                : Math.Max(1, (int)Math.Ceiling((a.Date_end - a.Date_start).TotalHours)),
            HallNumber = a.Hall?.Number_hall ?? "",
            Sum = a.Sum,
            Status = string.IsNullOrEmpty(a.Status) ? HallRentalStatus.Active : a.Status,
            CanCancel = (string.IsNullOrEmpty(a.Status) ? HallRentalStatus.Active : a.Status) == HallRentalStatus.Active
                && a.Date_start > DateTime.Now.AddHours(24)
        };
    }
}
