using APIGroove.DataBaseContext;
using APIGroove.Interfaces;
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
            return await _context.ArendaHalls
                .Where(a => a.Id_user == userId)
                .Include(a => a.Hall)
                .Select(a => new ArendaListDto
                {
                    IdArenda = a.Id_arenda,
                    DateArenda = a.Date_arenda,
                    StartTime = a.Date_start,
                    EndTime = a.Date_end,
                    DurationHours = (int)(a.Date_end - a.Date_start).TotalHours,
                    HallNumber = a.Hall.Number_hall,
                    Sum = a.Sum
                }).ToListAsync();
        }

        public async Task<List<ArendaListDto>> GetUserArendasByWeekAsync(int userId, DateTime weekStart, DateTime weekEnd)
        {
            return await _context.ArendaHalls
                .Where(a => a.Id_user == userId && a.Date_start >= weekStart && a.Date_start <= weekEnd)
                .Include(a => a.Hall)
                .Select(a => new ArendaListDto
                {
                    IdArenda = a.Id_arenda,
                    DateArenda = a.Date_arenda,
                    StartTime = a.Date_start,
                    EndTime = a.Date_end,
                    DurationHours = (int)(a.Date_end - a.Date_start).TotalHours,
                    HallNumber = a.Hall.Number_hall,
                    Sum = a.Sum
                }).ToListAsync();
        }

        public async Task<bool> CancelArendaAsync(int arendaId, int userId)
        {
            var arenda = await _context.ArendaHalls
                .Include(a => a.Hall)
                .FirstOrDefaultAsync(a => a.Id_arenda == arendaId && a.Id_user == userId);

            if (arenda == null)
                return false;

            if (DateTime.Now >= arenda.Date_start.AddHours(-24))
                return false; // Нельзя отменить

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Id_user == userId);
            if (user == null)
                return false;

            // Вернуть деньги
            user.Balance += arenda.Sum;

            _context.ArendaHalls.Remove(arenda);
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
