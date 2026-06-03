using APIGroove.DataBaseContext;
using APIGroove.Interfaces;
using APIGroove.Model;
using APIGroove.Requests;
using Microsoft.EntityFrameworkCore;

namespace APIGroove.Service
{
    public class AdminScheduleWeekService : IAdminScheduleWeekService
    {
        private readonly ApplicationDbContext _context;
        private readonly IScheduleDraftService _draftService;

        public AdminScheduleWeekService(ApplicationDbContext context, IScheduleDraftService draftService)
        {
            _context = context;
            _draftService = draftService;
        }

        public async Task<AdminWeekScheduleDto> GetWeekAsync(DateTime weekStart, string type)
        {
            var monday = ScheduleSlotConstants.WeekMonday(weekStart);
            var sunday = monday.AddDays(6);
            var filter = (type ?? "all").ToLowerInvariant();

            var groups = filter is "all" or "group"
                ? await _context.GroupClasses
                    .Include(g => g.Type).Include(g => g.TrainerUser).Include(g => g.Hall)
                    .Where(g => g.DateTime_start.Date >= monday && g.DateTime_start.Date <= sunday)
                    .ToListAsync()
                : new List<GroupClass>();

            var personals = filter is "all" or "personal"
                ? await _context.PersClasses
                    .Include(p => p.Type).Include(p => p.TrainerUser).Include(p => p.Hall).Include(p => p.User)
                    .Where(p => p.Date_pers_class.Date >= monday && p.Date_pers_class.Date <= sunday)
                    .ToListAsync()
                : new List<PersClass>();

            var trainerIds = groups.Select(g => g.Id_user)
                .Concat(personals.Select(p => p.Id_user_trainer))
                .Distinct()
                .OrderBy(id => id)
                .ToList();
            var colorMap = trainerIds.Select((id, idx) => (id, idx)).ToDictionary(x => x.id, x => x.idx);

            var slotTimes = ScheduleSlotConstants.SlotStartTimes.Select(t => t.ToString("HH:mm")).ToList();
            var days = new List<AdminWeekDayColumnDto>();

            for (var i = 0; i < 7; i++)
            {
                var date = monday.AddDays(i);
                var cells = new List<AdminWeekCellDto>();

                foreach (var slotTime in ScheduleSlotConstants.SlotStartTimes)
                {
                    var start = ScheduleSlotConstants.CombineDateAndTime(date, slotTime);
                    AdminWeekLessonDto? lesson = null;

                    if (filter is "all" or "group")
                    {
                        var g = groups.FirstOrDefault(x =>
                            x.DateTime_start.Date == date.Date &&
                            x.DateTime_start.Hour == start.Hour &&
                            x.DateTime_start.Minute == start.Minute);
                        if (g != null)
                        {
                            var reg = await _context.RegistryLists.CountAsync(r =>
                                r.Id_class == g.Id_group_class && r.Status == RegistryListStatus.Active);
                            lesson = new AdminWeekLessonDto
                            {
                                Id = g.Id_group_class,
                                LessonType = "group",
                                Direction = g.Type?.Name_type ?? "",
                                DirectionId = g.Id_type,
                                Trainer = BuildShortName(g.TrainerUser),
                                TrainerId = g.Id_user,
                                Hall = g.Hall?.Number_hall?.Trim() ?? "",
                                HallId = g.Id_hall,
                                Status = g.Status,
                                RegisteredCount = reg,
                                MaxCapacity = g.Max_capacity,
                                Places = $"{reg}/{g.Max_capacity}",
                                TrainerColorIndex = colorMap.GetValueOrDefault(g.Id_user, 0)
                            };
                        }
                    }

                    if (lesson == null && filter is "all" or "personal")
                    {
                        var p = personals.FirstOrDefault(x =>
                            x.Date_pers_class.Date == date.Date &&
                            x.Date_pers_class.Hour == start.Hour &&
                            x.Date_pers_class.Minute == start.Minute);
                        if (p != null)
                        {
                            lesson = new AdminWeekLessonDto
                            {
                                Id = p.Id_pers_class,
                                LessonType = "personal",
                                Direction = p.Type?.Name_type ?? "Персональное",
                                DirectionId = p.Id_type,
                                Trainer = BuildShortName(p.TrainerUser),
                                TrainerId = p.Id_user_trainer,
                                Hall = p.Hall?.Number_hall?.Trim() ?? "",
                                HallId = p.Id_hall,
                                Status = p.Status,
                                Client = p.Id_user.HasValue
                                    ? BuildShortName(p.User?.Familia_user, p.User?.Name_user, p.User?.Patronymic)
                                    : null,
                                TrainerColorIndex = colorMap.GetValueOrDefault(p.Id_user_trainer, 0)
                            };
                        }
                    }

                    cells.Add(new AdminWeekCellDto
                    {
                        StartTime = slotTime.ToString("HH:mm"),
                        Lesson = lesson
                    });
                }

                days.Add(new AdminWeekDayColumnDto { Date = date, Cells = cells });
            }

            var weekClasses = await _context.GroupClasses
                .Where(g => g.DateTime_start.Date >= monday && g.DateTime_start.Date <= sunday)
                .Select(g => g.Status)
                .ToListAsync();
            var weekPers = await _context.PersClasses
                .Where(p => p.Date_pers_class.Date >= monday && p.Date_pers_class.Date <= sunday)
                .Select(p => p.Status)
                .ToListAsync();
            var allStatuses = weekClasses.Concat(weekPers).ToList();

            return new AdminWeekScheduleDto
            {
                WeekStart = monday,
                SlotTimes = slotTimes,
                Days = days,
                HasDraft = allStatuses.Any(s => s == ScheduleStatus.Draft),
                IsFullyPublished = allStatuses.Any() && allStatuses.All(s => s == ScheduleStatus.Published)
            };
        }

        public async Task<ScheduleValidationResultDto> ValidateWeekAsync(DateTime weekStart)
        {
            var monday = ScheduleSlotConstants.WeekMonday(weekStart);
            var sunday = monday.AddDays(6);
            var result = new ScheduleValidationResultDto
            {
                TotalGroupSlots = ScheduleSlotConstants.SlotStartTimes.Length * 7
            };

            var groups = await _context.GroupClasses
                .Include(g => g.TrainerUser).Include(g => g.Hall).Include(g => g.Type)
                .Where(g => g.DateTime_start.Date >= monday && g.DateTime_start.Date <= sunday)
                .ToListAsync();

            var personals = await _context.PersClasses
                .Include(p => p.TrainerUser).Include(p => p.Hall)
                .Where(p => p.Date_pers_class.Date >= monday && p.Date_pers_class.Date <= sunday)
                .ToListAsync();

            result.EmptyGroupSlots = result.TotalGroupSlots - groups.Count;

            if (result.EmptyGroupSlots > 0)
                result.Warnings.Add($"Не заполнено групповых слотов: {result.EmptyGroupSlots} из {result.TotalGroupSlots}");

            for (var i = 0; i < groups.Count; i++)
            {
                for (var j = i + 1; j < groups.Count; j++)
                {
                    if (RangesOverlap(
                            groups[i].DateTime_start,
                            ScheduleSlotConstants.SlotEnd(groups[i].DateTime_start),
                            groups[j].DateTime_start,
                            ScheduleSlotConstants.SlotEnd(groups[j].DateTime_start)) &&
                        groups[i].Id_hall == groups[j].Id_hall)
                    {
                        result.Errors.Add(
                            $"Конфликт зала {groups[i].Hall?.Number_hall}: {FormatLesson(groups[i])} и {FormatLesson(groups[j])}");
                    }
                }
            }

            var allLessons = groups.Select(g => new LessonSlot(g.Id_user, g.DateTime_start, ScheduleSlotConstants.SlotEnd(g.DateTime_start), "групповое", g.Id_group_class))
                .Concat(personals.Select(p => new LessonSlot(p.Id_user_trainer, p.Date_pers_class, ScheduleSlotConstants.SlotEnd(p.Date_pers_class), "персональное", p.Id_pers_class)))
                .ToList();

            for (var i = 0; i < allLessons.Count; i++)
            {
                for (var j = i + 1; j < allLessons.Count; j++)
                {
                    if (allLessons[i].TrainerId == allLessons[j].TrainerId &&
                        RangesOverlap(allLessons[i].Start, allLessons[i].End, allLessons[j].Start, allLessons[j].End))
                    {
                        result.Errors.Add(
                            $"Тренер занят дважды: {allLessons[i].Label} и {allLessons[j].Label} ({allLessons[i].Start:dd.MM HH:mm})");
                    }
                }
            }

            return result;
        }

        public async Task<PublishScheduleResultDto> PublishWeekAsync(DateTime weekStart)
        {
            var validation = await ValidateWeekAsync(weekStart);
            if (!validation.CanPublish)
            {
                return new PublishScheduleResultDto
                {
                    Success = false,
                    Message = "Публикация невозможна: есть ошибки валидации",
                    Warnings = validation.Errors
                };
            }

            var monday = ScheduleSlotConstants.WeekMonday(weekStart);
            var sunday = monday.AddDays(6);

            var groups = await _context.GroupClasses
                .Where(g => g.DateTime_start.Date >= monday && g.DateTime_start.Date <= sunday && g.Status == ScheduleStatus.Draft)
                .ToListAsync();
            var personals = await _context.PersClasses
                .Where(p => p.Date_pers_class.Date >= monday && p.Date_pers_class.Date <= sunday && p.Status == ScheduleStatus.Draft)
                .ToListAsync();

            foreach (var g in groups) g.Status = ScheduleStatus.Published;
            foreach (var p in personals) p.Status = ScheduleStatus.Published;
            await _context.SaveChangesAsync();

            return new PublishScheduleResultDto
            {
                Success = true,
                Message = "Расписание опубликовано",
                Warnings = validation.Warnings,
                PublishedGroup = groups.Count,
                PublishedPersonal = personals.Count
            };
        }

        public async Task<(bool Ok, string? Error, int? Id)> AdminCreateGroupAsync(AdminCreateGroupDraftDto dto)
        {
            var create = new CreateGroupDraftDto
            {
                TrainerId = dto.TrainerId,
                Date = dto.Date,
                StartTime = dto.StartTime,
                DirectionId = dto.DirectionId,
                HallId = dto.HallId
            };
            return await _draftService.CreateGroupDraftAsync(create);
        }

        public async Task<(bool Ok, string? Error)> AdminUpdateGroupAsync(int id, AdminUpdateGroupDraftDto dto)
        {
            var gc = await _context.GroupClasses.FindAsync(id);
            if (gc == null) return (false, "Не найдено");

            if (dto.TrainerId.HasValue) gc.Id_user = dto.TrainerId.Value;
            if (dto.DirectionId.HasValue) gc.Id_type = dto.DirectionId.Value;
            if (dto.HallId.HasValue) gc.Id_hall = dto.HallId.Value;

            if (dto.Date.HasValue && !string.IsNullOrWhiteSpace(dto.StartTime) &&
                TryParseSlot(dto.StartTime, out var time))
            {
                var start = ScheduleSlotConstants.CombineDateAndTime(dto.Date.Value.Date, time);
                if (await _context.GroupClasses.AnyAsync(g =>
                        g.Id_group_class != id && g.DateTime_start == start))
                    return (false, "Слот занят другим групповым занятием");
                gc.DateTime_start = start;
            }

            await _context.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool Ok, string? Error)> AdminDeleteGroupAsync(int id)
        {
            var gc = await _context.GroupClasses.FindAsync(id);
            if (gc == null) return (false, "Не найдено");
            if (gc.Status == ScheduleStatus.Published)
            {
                var registered = await _context.RegistryLists.CountAsync(r =>
                    r.Id_class == id && r.Status == RegistryListStatus.Active);
                if (registered > 0)
                    return (false, "Нельзя удалить: на занятие есть записи клиентов");
            }
            _context.GroupClasses.Remove(gc);
            await _context.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool Ok, string? Error, int? Id)> AdminCreatePersonalAsync(AdminCreatePersonalDraftDto dto)
        {
            var create = new CreatePersonalDraftDto
            {
                TrainerId = dto.TrainerId,
                Date = dto.Date,
                StartTime = dto.StartTime,
                DirectionId = dto.DirectionId,
                HallId = dto.HallId
            };
            return await _draftService.CreatePersonalDraftAsync(create);
        }

        public async Task<(bool Ok, string? Error)> AdminUpdatePersonalAsync(int id, AdminUpdatePersonalDraftDto dto)
        {
            var pc = await _context.PersClasses.FindAsync(id);
            if (pc == null) return (false, "Не найдено");

            if (dto.TrainerId.HasValue) pc.Id_user_trainer = dto.TrainerId.Value;
            if (dto.DirectionId.HasValue) pc.Id_type = dto.DirectionId.Value;
            if (dto.HallId.HasValue) pc.Id_hall = dto.HallId.Value;

            if (dto.Date.HasValue && !string.IsNullOrWhiteSpace(dto.StartTime) &&
                TryParseSlot(dto.StartTime, out var time))
            {
                pc.Date_pers_class = ScheduleSlotConstants.CombineDateAndTime(dto.Date.Value.Date, time);
            }

            await _context.SaveChangesAsync();
            return (true, null);
        }

        public async Task<(bool Ok, string? Error)> AdminDeletePersonalAsync(int id)
        {
            var pc = await _context.PersClasses.FindAsync(id);
            if (pc == null) return (false, "Не найдено");
            if (pc.Id_user.HasValue) return (false, "Нельзя удалить занятие с клиентом");
            _context.PersClasses.Remove(pc);
            await _context.SaveChangesAsync();
            return (true, null);
        }

        private record LessonSlot(int TrainerId, DateTime Start, DateTime End, string Type, int Id)
        {
            public string Label => $"{Type} #{Id}";
        }

        private static bool RangesOverlap(DateTime s1, DateTime e1, DateTime s2, DateTime e2) =>
            s1 < e2 && e1 > s2;

        private static bool TryParseSlot(string startTime, out TimeOnly time)
        {
            time = default;
            var parts = startTime.Split(':');
            if (parts.Length < 2) return false;
            if (!int.TryParse(parts[0], out var h) || !int.TryParse(parts[1], out var m)) return false;
            time = new TimeOnly(h, m);
            return true;
        }

        private static string FormatLesson(GroupClass g) =>
            $"{g.Type?.Name_type} {g.DateTime_start:dd.MM HH:mm}";

        private static string BuildShortName(User? t) =>
            BuildShortName(t?.Familia_user, t?.Name_user, t?.Patronymic);

        private static string BuildShortName(string? familia, string? name, string? patronymic)
        {
            if (string.IsNullOrWhiteSpace(familia)) return "";
            var initial = string.IsNullOrWhiteSpace(name) ? "" : $" {name[0]}.";
            var pat = string.IsNullOrWhiteSpace(patronymic) ? "" : $"{patronymic[0]}.";
            return $"{familia}{initial}{pat}".Trim();
        }
    }
}
