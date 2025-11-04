using APIGroove.DataBaseContext;
using APIGroove.Interfaces;
using APIGroove.Model;
using APIGroove.Requests;
using Microsoft.EntityFrameworkCore;

namespace APIGroove.Service
{
    public class ArendaService : IArendaService
    {
        private readonly ApplicationDbContext _context;
        private const int PricePerHour = 600;
        private const int RentHallId = 2; // например, ID арендного зала

        public ArendaService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<List<FreeHourDto>> GetAvailableHoursAsync(DateTime date)
        {
            var busyTimes = await _context.ArendaHalls
                .Where(a => a.Id_hall == RentHallId && a.Date_start.Date == date.Date)
                .ToListAsync();

            var busyHours = new HashSet<int>();
            foreach (var a in busyTimes)
            {
                for (int h = a.Date_start.Hour; h < a.Date_end.Hour; h++)
                    busyHours.Add(h);
            }

            var result = new List<FreeHourDto>();
            for (int hour = 9; hour <= 22; hour++)
            {
                if (!busyHours.Contains(hour))
                    result.Add(new FreeHourDto { Hour = hour });
            }

            return result;
        }

        public async Task<int> RentHallAsync(ArendaRequestDto request)
        {
            if (request.DurationHours < 1 || request.DurationHours > 4)
                throw new ArgumentException("Длительность аренды должна быть от 1 до 4 часов.");

            var start = request.Date.Date.AddHours(request.StartHour);
            var end = start.AddHours(request.DurationHours);

            var conflicts = await _context.ArendaHalls
                .Where(a => a.Id_hall == RentHallId &&
                            a.Date_start < end &&
                            a.Date_end > start)
                .AnyAsync();

            if (conflicts)
                throw new Exception("На выбранное время зал уже занят.");

            var user = await _context.Users.FindAsync(request.UserId);
            var total = request.DurationHours * PricePerHour;

            if (user.Balance < total)
                throw new Exception("Недостаточно средств на балансе.");

            var arenda = new ArendaHall
            {
                Id_user = user.Id_user,
                Id_hall = RentHallId,
                Date_start = start,
                Date_end = end,
                Date_arenda = DateTime.Now,
                Price_hour = PricePerHour,
                Sum = total,
                Is_busy = true
            };

            user.Balance -= total;

            _context.ArendaHalls.Add(arenda);
            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            return arenda.Id_arenda;
        }
    }
}
