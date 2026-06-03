using APIGroove.DataBaseContext;
using APIGroove.Interfaces;
using APIGroove.Model;
using APIGroove.Requests;
using Microsoft.EntityFrameworkCore;

namespace APIGroove.Service
{
    public class ScheduleDraftService : IScheduleDraftService
    {
        private readonly ApplicationDbContext _context;

        public ScheduleDraftService(ApplicationDbContext context)
        {
            _context = context;
        }

        public WeekSlotTemplateDto GetWeekSlotTemplate(DateTime weekStart)
        {
            var monday = ScheduleSlotConstants.WeekMonday(weekStart);
            var times = ScheduleSlotConstants.SlotStartTimes
                .Select(t => t.ToString("HH:mm"))
                .ToList();

            var days = new List<DaySlotTemplateDto>();
            for (var i = 0; i < 7; i++)
            {
                var date = monday.AddDays(i);
                days.Add(new DaySlotTemplateDto
                {
                    Date = date,
                    DayName = date.ToString("dddd"),
                    SlotTimes = times
                });
            }

            return new WeekSlotTemplateDto { WeekStart = monday, Days = days };
        }

        public async Task<TrainerGroupSlotWeekDto> GetTrainerGroupSlotsWeekAsync(int trainerId, DateTime weekStart)
        {
            var monday = ScheduleSlotConstants.WeekMonday(weekStart);
            var sunday = monday.AddDays(6);

            var weekClasses = await _context.GroupClasses
                .Include(g => g.Type)
                .Include(g => g.Hall)
                .Where(g => g.DateTime_start.Date >= monday && g.DateTime_start.Date <= sunday)
                .ToListAsync();

            var days = new List<TrainerGroupDaySlotsDto>();
            for (var i = 0; i < 7; i++)
            {
                var date = monday.AddDays(i);
                var cells = new List<TrainerGroupSlotCellDto>();

                foreach (var slotTime in ScheduleSlotConstants.SlotStartTimes)
                {
                    var start = ScheduleSlotConstants.CombineDateAndTime(date, slotTime);
                    var match = weekClasses.FirstOrDefault(g =>
                        g.DateTime_start.Date == date.Date &&
                        g.DateTime_start.Hour == start.Hour &&
                        g.DateTime_start.Minute == start.Minute);

                    if (match == null)
                    {
                        cells.Add(new TrainerGroupSlotCellDto
                        {
                            StartTime = slotTime.ToString("HH:mm"),
                            State = "Free"
                        });
                    }
                    else if (match.Id_user == trainerId)
                    {
                        cells.Add(new TrainerGroupSlotCellDto
                        {
                            StartTime = slotTime.ToString("HH:mm"),
                            State = "Mine",
                            GroupClassId = match.Id_group_class,
                            Direction = match.Type?.Name_type,
                            Hall = match.Hall?.Number_hall?.Trim(),
                            DirectionId = match.Id_type,
                            HallId = match.Id_hall,
                            Status = match.Status
                        });
                    }
                    else
                    {
                        cells.Add(new TrainerGroupSlotCellDto
                        {
                            StartTime = slotTime.ToString("HH:mm"),
                            State = "Occupied",
                            Direction = match.Type?.Name_type,
                            Hall = match.Hall?.Number_hall?.Trim()
                        });
                    }
                }

                days.Add(new TrainerGroupDaySlotsDto { Date = date, Slots = cells });
            }

            return new TrainerGroupSlotWeekDto { WeekStart = monday, Days = days };
        }

        public async Task<PersonalSlotsDayDto> GetTrainerPersonalSlotsDayAsync(int trainerId, DateTime day)
        {
            var date = day.Date;
            var hasGroup = await _context.GroupClasses.AnyAsync(g =>
                g.Id_user == trainerId && g.DateTime_start.Date == date);

            var dayGroups = await _context.GroupClasses
                .Where(g => g.Id_user == trainerId && g.DateTime_start.Date == date)
                .ToListAsync();

            var dayPersonal = await _context.PersClasses
                .Include(p => p.Type)
                .Include(p => p.Hall)
                .Where(p => p.Id_user_trainer == trainerId && p.Date_pers_class.Date == date)
                .ToListAsync();

            var personalHallId = await GetDefaultPersonalHallIdAsync();
            var dayPersonalHallBooked = await _context.PersClasses
                .Where(p =>
                    p.Id_hall == personalHallId &&
                    p.Date_pers_class.Date == date &&
                    p.Id_user != null)
                .ToListAsync();

            var slots = new List<PersonalSlotCellDto>();

            foreach (var slotTime in ScheduleSlotConstants.SlotStartTimes)
            {
                var start = ScheduleSlotConstants.CombineDateAndTime(date, slotTime);
                var end = ScheduleSlotConstants.SlotEnd(start);

                var mine = dayPersonal.FirstOrDefault(p =>
                    p.Date_pers_class.Hour == start.Hour &&
                    p.Date_pers_class.Minute == start.Minute);

                if (mine != null)
                {
                    slots.Add(new PersonalSlotCellDto
                    {
                        StartTime = slotTime.ToString("HH:mm"),
                        State = "Mine",
                        PersClassId = mine.Id_pers_class,
                        Direction = mine.Type?.Name_type,
                        Hall = mine.Hall?.Number_hall?.Trim(),
                        DirectionId = mine.Id_type,
                        HallId = mine.Id_hall
                    });
                    continue;
                }

                var blocked = !IsPersonalSlotAllowed(start, end, dayGroups, dayPersonal, dayPersonalHallBooked, personalHallId);
                slots.Add(new PersonalSlotCellDto
                {
                    StartTime = slotTime.ToString("HH:mm"),
                    State = blocked ? "Blocked" : "Free"
                });
            }

            return new PersonalSlotsDayDto
            {
                Date = date,
                HasGroupClass = hasGroup,
                Slots = slots
            };
        }

        public async Task<(bool Ok, string? Error, int? Id)> CreateGroupDraftAsync(CreateGroupDraftDto dto)
        {
            if (!TryParseSlotTime(dto.StartTime, out var time))
                return (false, "Некорректное время слота", null);

            var start = ScheduleSlotConstants.CombineDateAndTime(dto.Date.Date, time);
            if (!IsValidSlotTime(time))
                return (false, "Время не входит в список слотов студии", null);

            var hallId = dto.HallId ?? await GetDefaultGroupHallIdAsync();
            if (hallId == null)
                return (false, "Не найден зал для групповых занятий", null);

            if (await HasGroupSlotConflictAsync(start, null))
                return (false, "На это время уже есть групповое занятие", null);

            if (await IsTrainerBusyAsync(dto.TrainerId, start, ScheduleSlotConstants.SlotEnd(start), null, null))
                return (false, "У вас уже есть занятие в это время", null);

            var allowed = await GetTrainerDirectionIdsAsync(dto.TrainerId);
            if (allowed.Any() && !allowed.Contains(dto.DirectionId))
                return (false, "Вы не ведёте это направление", null);

            var gc = new GroupClass
            {
                Id_user = dto.TrainerId,
                Id_type = dto.DirectionId,
                Id_hall = hallId.Value,
                DateTime_start = start,
                Duration = ScheduleSlotConstants.SlotDurationMinutes,
                Max_capacity = 10,
                Status = ScheduleStatus.Draft
            };
            _context.GroupClasses.Add(gc);
            await _context.SaveChangesAsync();
            return (true, null, gc.Id_group_class);
        }

        public async Task<(bool Ok, string? Error)> DeleteGroupDraftAsync(int id, int trainerId)
        {
            var gc = await _context.GroupClasses.FindAsync(id);
            if (gc == null) return (false, "Занятие не найдено");
            if (gc.Id_user != trainerId) return (false, "Нельзя удалить чужое занятие");
            if (gc.Status != ScheduleStatus.Draft) return (false, "Можно удалять только черновики");

            _context.GroupClasses.Remove(gc);
            await _context.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool Ok, string? Error, int? Id)> CreatePersonalDraftAsync(CreatePersonalDraftDto dto)
        {
            if (!TryParseSlotTime(dto.StartTime, out var time))
                return (false, "Некорректное время слота", null);

            var date = dto.Date.Date;
            var hasGroup = await _context.GroupClasses.AnyAsync(g =>
                g.Id_user == dto.TrainerId && g.DateTime_start.Date == date);
            if (!hasGroup)
                return (false, "Персональные занятия возможны только в дни с групповым занятием", null);

            var start = ScheduleSlotConstants.CombineDateAndTime(date, time);
            if (!IsValidSlotTime(time))
                return (false, "Время не входит в список слотов студии", null);

            var hallId = dto.HallId ?? await GetDefaultPersonalHallIdAsync();
            var dayGroups = await _context.GroupClasses
                .Where(g => g.Id_user == dto.TrainerId && g.DateTime_start.Date == date)
                .ToListAsync();
            var dayPersonal = await _context.PersClasses
                .Where(p => p.Id_user_trainer == dto.TrainerId && p.Date_pers_class.Date == date)
                .ToListAsync();
            var hallBooked = await _context.PersClasses
                .Where(p =>
                    p.Id_hall == hallId &&
                    p.Date_pers_class.Date == date &&
                    p.Id_user != null)
                .ToListAsync();

            var end = ScheduleSlotConstants.SlotEnd(start);
            if (!IsPersonalSlotAllowed(start, end, dayGroups, dayPersonal, hallBooked, hallId))
                return (false, "Слот недоступен для персонального занятия", null);

            if (await IsTrainerBusyAsync(dto.TrainerId, start, end, null, null))
                return (false, "У вас уже есть занятие в это время", null);

            if (dto.DirectionId.HasValue)
            {
                var allowed = await GetTrainerDirectionIdsAsync(dto.TrainerId);
                if (allowed.Any() && !allowed.Contains(dto.DirectionId.Value))
                    return (false, "Вы не ведёте это направление", null);
            }

            var pc = new PersClass
            {
                Id_user_trainer = dto.TrainerId,
                Id_type = dto.DirectionId,
                Id_hall = hallId,
                Date_pers_class = start,
                Duration = ScheduleSlotConstants.SlotDurationMinutes,
                Status = ScheduleStatus.Draft,
                Id_user = null,
                Attendance = "Pending"
            };
            _context.PersClasses.Add(pc);
            await _context.SaveChangesAsync();
            return (true, null, pc.Id_pers_class);
        }

        public async Task<(bool Ok, string? Error)> DeletePersonalDraftAsync(int id, int trainerId)
        {
            var pc = await _context.PersClasses.FindAsync(id);
            if (pc == null) return (false, "Занятие не найдено");
            if (pc.Id_user_trainer != trainerId) return (false, "Нельзя удалить чужое занятие");
            if (pc.Status != ScheduleStatus.Draft) return (false, "Можно удалять только черновики");
            if (pc.Id_user.HasValue)
                return (false, "Нельзя удалить занятие с записанным клиентом");

            _context.PersClasses.Remove(pc);
            await _context.SaveChangesAsync();
            return (true, null);
        }

        public async Task<List<TypeClassDto>> GetTrainerDirectionsAsync(int trainerId)
        {
            var typeIds = await _context.TrainerTypeClasses
                .Where(tt => tt.Id_user == trainerId)
                .Select(tt => tt.Id_type)
                .ToListAsync();

            var query = _context.TypeClasses.AsQueryable();
            if (typeIds.Any())
                query = query.Where(t => typeIds.Contains(t.Id_type));

            return await query
                .OrderBy(t => t.Name_type)
                .Select(t => new TypeClassDto
                {
                    Id = t.Id_type,
                    Name = t.Name_type ?? "",
                    Description = t.Discription
                })
                .ToListAsync();
        }

        public Task<bool> TrainerBelongsToUserAsync(int trainerId, int userId) =>
            _context.Users.AnyAsync(u => u.Id_user == userId && u.Id_user == trainerId && u.Role == "Trainer");

        private static bool TryParseSlotTime(string startTime, out TimeOnly time)
        {
            time = default;
            var parts = startTime.Split(':');
            if (parts.Length < 2) return false;
            if (!int.TryParse(parts[0], out var h) || !int.TryParse(parts[1], out var m)) return false;
            time = new TimeOnly(h, m);
            return true;
        }

        private static bool IsValidSlotTime(TimeOnly time) =>
            ScheduleSlotConstants.SlotStartTimes.Any(t => t == time);

        private async Task<bool> HasGroupSlotConflictAsync(DateTime start, int? excludeId)
        {
            return await _context.GroupClasses.AnyAsync(g =>
                g.Id_group_class != excludeId &&
                g.DateTime_start == start);
        }

        private async Task<bool> IsTrainerBusyAsync(
            int trainerId, DateTime start, DateTime end, int? excludeGroupId, int? excludePersId)
        {
            var groupConflict = await _context.GroupClasses.AnyAsync(g =>
                (!excludeGroupId.HasValue || g.Id_group_class != excludeGroupId.Value) &&
                g.Id_user == trainerId &&
                g.DateTime_start < end &&
                g.DateTime_start.AddMinutes(g.Duration > 0 ? g.Duration : ScheduleSlotConstants.SlotDurationMinutes) > start);

            if (groupConflict) return true;

            return await _context.PersClasses.AnyAsync(p =>
                (!excludePersId.HasValue || p.Id_pers_class != excludePersId.Value) &&
                p.Id_user_trainer == trainerId &&
                p.Date_pers_class < end &&
                p.Date_pers_class.AddMinutes(p.Duration > 0 ? p.Duration : ScheduleSlotConstants.SlotDurationMinutes) > start);
        }

        private static bool IsPersonalSlotAllowed(
            DateTime start,
            DateTime end,
            List<GroupClass> dayGroups,
            List<PersClass> trainerPersonal,
            List<PersClass> hallBookedByClient,
            int hallId)
        {
            foreach (var g in dayGroups)
            {
                var gEnd = ScheduleSlotConstants.SlotEnd(g.DateTime_start);
                var blockUntil = gEnd.AddMinutes(ScheduleSlotConstants.BreakAfterGroupMinutes);
                if (start < blockUntil && end > g.DateTime_start)
                    return false;
            }

            // Тот же тренер не может открыть два слота на одно время.
            foreach (var p in trainerPersonal)
            {
                if (RangesOverlap(start, end, p.Date_pers_class, ScheduleSlotConstants.SlotEnd(p.Date_pers_class)))
                    return false;
            }

            // Зал занят только если в это время уже есть персональное с записанным клиентом.
            foreach (var p in hallBookedByClient.Where(p => p.Id_hall == hallId))
            {
                if (RangesOverlap(start, end, p.Date_pers_class, ScheduleSlotConstants.SlotEnd(p.Date_pers_class)))
                    return false;
            }

            return true;
        }

        private static bool RangesOverlap(DateTime s1, DateTime e1, DateTime s2, DateTime e2) =>
            s1 < e2 && e1 > s2;

        private async Task<int?> GetDefaultGroupHallIdAsync()
        {
            var hall = await _context.Halls
                .Where(h => !h.Is_Rentable)
                .OrderBy(h => h.Id_hall)
                .FirstOrDefaultAsync();
            return hall?.Id_hall ?? (await _context.Halls.OrderBy(h => h.Id_hall).FirstOrDefaultAsync())?.Id_hall;
        }

        private async Task<int> GetDefaultPersonalHallIdAsync()
        {
            var rentable = await _context.Halls
                .Where(h => h.Is_Rentable)
                .OrderBy(h => h.Id_hall)
                .FirstOrDefaultAsync();
            if (rentable != null) return rentable.Id_hall;

            var any = await _context.Halls.OrderByDescending(h => h.Is_Rentable).FirstAsync();
            return any.Id_hall;
        }

        private async Task<List<int>> GetTrainerDirectionIdsAsync(int trainerId) =>
            await _context.TrainerTypeClasses
                .Where(tt => tt.Id_user == trainerId)
                .Select(tt => tt.Id_type)
                .ToListAsync();
    }
}
