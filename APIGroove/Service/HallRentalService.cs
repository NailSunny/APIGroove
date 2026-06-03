using APIGroove.DataBaseContext;
using APIGroove.Interfaces;
using APIGroove.Model;
using APIGroove.Requests;
using Microsoft.EntityFrameworkCore;

namespace APIGroove.Service
{
    public class HallRentalService : IHallRentalService
    {
        private readonly ApplicationDbContext _context;

        public HallRentalService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> GetPersonalRentableHallIdAsync(int? hallId)
        {
            if (hallId.HasValue)
            {
                var hall = await _context.Halls.FindAsync(hallId.Value);
                if (hall == null)
                    throw new ArgumentException("Зал не найден.");
                if (!hall.Is_Rentable)
                    throw new ArgumentException("Арендовать можно только зал для персональных занятий.");
                return hall.Id_hall;
            }

            var rentable = await _context.Halls
                .Where(h => h.Is_Rentable)
                .OrderBy(h => h.Id_hall)
                .FirstOrDefaultAsync();

            if (rentable != null)
                return rentable.Id_hall;

            throw new InvalidOperationException(
                "Не настроен зал для персональных занятий (Is_Rentable).");
        }

        public async Task<List<AvailableSlotDto>> GetAvailableSlotsAsync(DateTime date, int hallId)
        {
            var today = DateTime.Today;
            if (!HallRentalSlotHelper.IsDateAllowedForClient(date, today))
                return new List<AvailableSlotDto>();

            var personalBusy = await _context.PersClasses
                .Where(p =>
                    p.Id_hall == hallId &&
                    p.Date_pers_class.Date == date.Date &&
                    p.Status == ScheduleStatus.Published &&
                    p.Id_user != null)
                .Select(p => new { p.Date_pers_class, End = p.Date_pers_class.AddMinutes(p.Duration) })
                .ToListAsync();

            var activeRentals = await _context.ArendaHalls
                .Where(a =>
                    a.Id_hall == hallId &&
                    a.Date_start.Date == date.Date &&
                    a.Status == HallRentalStatus.Active)
                .ToListAsync();

            var rentalIntervals = activeRentals
                .SelectMany(HallRentalSlotHelper.GetRentalIntervals)
                .ToList();

            var now = DateTime.Now;
            var result = new List<AvailableSlotDto>();

            foreach (var slotStart in ScheduleSlotConstants.SlotStartTimes)
            {
                if (HallRentalSlotHelper.IsSlotInPast(date, slotStart, now))
                    continue;

                var intervalStart = ScheduleSlotConstants.CombineDateAndTime(date, slotStart);
                var intervalEnd = ScheduleSlotConstants.SlotEnd(intervalStart);

                var blockedByPersonal = personalBusy.Any(p =>
                    HallRentalSlotHelper.RangesOverlap(
                        intervalStart, intervalEnd, p.Date_pers_class, p.End));

                if (blockedByPersonal)
                    continue;

                var blockedByRental = rentalIntervals.Any(r =>
                    HallRentalSlotHelper.RangesOverlap(
                        intervalStart, intervalEnd, r.Start, r.End));

                if (blockedByRental)
                    continue;

                result.Add(new AvailableSlotDto
                {
                    StartTime = slotStart.ToString("HH:mm")
                });
            }

            return result;
        }

        public async Task<CreateHallRentalResultDto> CreateRentalAsync(int userId, CreateHallRentalDto dto)
        {
            var today = DateTime.Today;
            var date = dto.Date.Date;

            if (!HallRentalSlotHelper.IsDateAllowedForClient(date, today))
                throw new ArgumentException(
                    "Аренда доступна только на текущую и следующую неделю.");

            var hallId = await GetPersonalRentableHallIdAsync(dto.HallId);
            var slotGroups = ResolveSlotGroups(dto);

            var allIntervals = new List<(DateTime Start, DateTime End)>();
            foreach (var group in slotGroups)
            {
                foreach (var interval in HallRentalSlotHelper.GetSlotIntervals(
                             date, group.Start, group.DurationHours))
                {
                    allIntervals.Add(interval);
                }
            }

            var personalBusy = await _context.PersClasses
                .Where(p =>
                    p.Id_hall == hallId &&
                    p.Date_pers_class.Date == date &&
                    p.Status == ScheduleStatus.Published &&
                    p.Id_user != null)
                .Select(p => new { p.Date_pers_class, End = p.Date_pers_class.AddMinutes(p.Duration) })
                .ToListAsync();

            var activeRentals = await _context.ArendaHalls
                .Where(a =>
                    a.Id_hall == hallId &&
                    a.Date_start.Date == date &&
                    a.Status == HallRentalStatus.Active)
                .ToListAsync();

            var rentalIntervals = activeRentals
                .SelectMany(HallRentalSlotHelper.GetRentalIntervals)
                .ToList();

            var now = DateTime.Now;
            foreach (var interval in allIntervals)
            {
                if (interval.Start <= now)
                    throw new InvalidOperationException("Нельзя забронировать прошедшее время.");

                if (personalBusy.Any(p =>
                        HallRentalSlotHelper.RangesOverlap(
                            interval.Start, interval.End, p.Date_pers_class, p.End)))
                    throw new InvalidOperationException(
                        "Выбранное время занято персональным занятием.");

                if (rentalIntervals.Any(r =>
                        HallRentalSlotHelper.RangesOverlap(
                            interval.Start, interval.End, r.Start, r.End)))
                    throw new InvalidOperationException(
                        "Выбранное время уже забронировано.");
            }

            var totalHours = slotGroups.Sum(g => g.DurationHours);
            var totalPrice = totalHours * HallRentalSlotHelper.PricePerHour;

            var user = await _context.Users.FindAsync(userId)
                ?? throw new InvalidOperationException("Пользователь не найден.");

            if (user.Balance < totalPrice)
                throw new InvalidOperationException("Недостаточно средств на балансе.");

            var hall = await _context.Halls.FindAsync(hallId);
            var entities = new List<ArendaHall>();

            foreach (var group in slotGroups)
            {
                var groupIntervals = HallRentalSlotHelper.GetSlotIntervals(
                    date, group.Start, group.DurationHours);
                var arenda = new ArendaHall
                {
                    Id_user = userId,
                    Id_hall = hallId,
                    Date_start = groupIntervals[0].Start,
                    Date_end = groupIntervals[^1].End,
                    Date_arenda = now,
                    Price_hour = HallRentalSlotHelper.PricePerHour,
                    Sum = group.DurationHours * HallRentalSlotHelper.PricePerHour,
                    Duration_hours = group.DurationHours,
                    Status = HallRentalStatus.Active,
                    Is_busy = true
                };
                _context.ArendaHalls.Add(arenda);
                entities.Add(arenda);
            }

            user.Balance -= totalPrice;
            await _context.SaveChangesAsync();

            var created = entities.Select(a => new HallRentalDto
            {
                Id = a.Id_arenda,
                HallId = hallId,
                HallNumber = hall?.Number_hall,
                Date = date,
                StartTime = TimeOnly.FromDateTime(a.Date_start).ToTimeSpan(),
                DurationHours = a.Duration_hours,
                TotalPrice = a.Sum,
                Status = a.Status,
                CreatedAt = a.Date_arenda
            }).ToList();

            return new CreateHallRentalResultDto
            {
                Rentals = created,
                TotalPrice = totalPrice
            };
        }

        /// <summary>Группы слотов: каждый отдельный StartTimes → 1 ч; StartTime+DurationHours → подряд.</summary>
        private static List<(TimeOnly Start, int DurationHours)> ResolveSlotGroups(CreateHallRentalDto dto)
        {
            if (dto.StartTimes is { Count: > 0 })
            {
                var groups = new List<(TimeOnly Start, int DurationHours)>();
                var seen = new HashSet<int>();
                foreach (var ts in dto.StartTimes.OrderBy(t => t))
                {
                    var start = TimeOnly.FromTimeSpan(ts);
                    var index = HallRentalSlotHelper.GetSlotIndex(start);
                    if (index < 0)
                        throw new ArgumentException($"Недопустимое время: {start}");
                    if (!seen.Add(index))
                        continue;
                    groups.Add((start, 1));
                }
                if (groups.Count == 0)
                    throw new ArgumentException("Укажите хотя бы один слот.");
                return groups;
            }

            if (!dto.StartTime.HasValue || !dto.DurationHours.HasValue || dto.DurationHours < 1)
                throw new ArgumentException("Укажите startTimes или startTime с durationHours.");

            var blockStart = TimeOnly.FromTimeSpan(dto.StartTime.Value);
            var slotIndex = HallRentalSlotHelper.GetSlotIndex(blockStart);
            if (slotIndex < 0)
                throw new ArgumentException("Недопустимое время начала.");

            if (slotIndex + dto.DurationHours.Value > ScheduleSlotConstants.SlotStartTimes.Length)
                throw new ArgumentException("Недопустимая длительность аренды.");

            return new List<(TimeOnly Start, int DurationHours)>
            {
                (blockStart, dto.DurationHours.Value)
            };
        }

        public async Task<List<ClientHallRentalDto>> GetClientRentalsAsync(int userId)
        {
            var now = DateTime.Now;
            var list = await _context.ArendaHalls
                .Include(a => a.Hall)
                .Where(a => a.Id_user == userId)
                .OrderByDescending(a => a.Date_start)
                .ToListAsync();

            return list.Select(a =>
            {
                var status = string.IsNullOrEmpty(a.Status) ? HallRentalStatus.Active : a.Status;
                if (status == HallRentalStatus.Active && a.Date_end <= now)
                    status = HallRentalStatus.Completed;

                var duration = a.Duration_hours > 0
                    ? a.Duration_hours
                    : Math.Max(1, (int)Math.Ceiling((a.Date_end - a.Date_start).TotalHours));

                return new ClientHallRentalDto
                {
                    Id = a.Id_arenda,
                    DateArenda = a.Date_arenda,
                    StartTime = a.Date_start,
                    EndTime = a.Date_end,
                    DurationHours = duration,
                    HallNumber = a.Hall?.Number_hall,
                    Sum = a.Sum,
                    Status = status,
                    CanCancel = status == HallRentalStatus.Active
                        && a.Date_start > now.AddHours(24)
                };
            }).ToList();
        }

        public async Task<bool> CancelClientRentalAsync(int rentalId, int userId, bool refundBalance = true)
        {
            var rental = await _context.ArendaHalls
                .FirstOrDefaultAsync(a => a.Id_arenda == rentalId && a.Id_user == userId);

            if (rental == null)
                return false;

            if (rental.Status == HallRentalStatus.Cancelled)
                return true;

            if (DateTime.Now >= rental.Date_start.AddHours(-24))
                return false;

            return await CancelRentalAsync(rentalId, refundBalance);
        }

        public async Task<List<AdminHallRentalDto>> GetAdminRentalsAsync(DateTime date, int? hallId)
        {
            var query = _context.ArendaHalls
                .Include(a => a.User)
                .Include(a => a.Hall)
                .Where(a => a.Date_start.Date == date.Date);

            if (hallId.HasValue)
                query = query.Where(a => a.Id_hall == hallId.Value);

            var list = await query
                .OrderBy(a => a.Date_start)
                .ToListAsync();

            var now = DateTime.Now;
            return list.Select(a =>
            {
                var startTime = TimeOnly.FromDateTime(a.Date_start);
                var status = string.IsNullOrEmpty(a.Status) ? HallRentalStatus.Active : a.Status;
                if (status == HallRentalStatus.Active && a.Date_end <= now)
                    status = HallRentalStatus.Completed;

                var canCancel = status == HallRentalStatus.Active
                    && a.Date_start > now.AddHours(24);

                return new AdminHallRentalDto
                {
                    Id = a.Id_arenda,
                    HallId = a.Id_hall,
                    HallNumber = a.Hall?.Number_hall,
                    Date = a.Date_start.Date,
                    StartTime = startTime.ToTimeSpan(),
                    DurationHours = a.Duration_hours > 0
                        ? a.Duration_hours
                        : Math.Max(1, (int)Math.Ceiling((a.Date_end - a.Date_start).TotalHours)),
                    TotalPrice = a.Sum,
                    Status = status,
                    ClientName = $"{a.User?.Familia_user} {a.User?.Name_user}".Trim(),
                    ClientPhone = a.User?.Phone,
                    CanCancel = canCancel
                };
            }).ToList();
        }

        public async Task<bool> CancelRentalAsync(int id, bool refundBalance = true)
        {
            var rental = await _context.ArendaHalls
                .Include(a => a.User)
                .FirstOrDefaultAsync(a => a.Id_arenda == id);

            if (rental == null)
                return false;

            if (rental.Status == HallRentalStatus.Cancelled)
                return true;

            if (rental.Date_end <= DateTime.Now)
                return false;

            if (rental.Date_start <= DateTime.Now.AddHours(24))
                return false;

            rental.Status = HallRentalStatus.Cancelled;
            rental.Is_busy = false;

            if (refundBalance && rental.User != null)
                rental.User.Balance += rental.Sum;

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
