using System.Globalization;
using System.Text;
using APIGroove.DataBaseContext;
using APIGroove.Interfaces;
using APIGroove.Model;
using APIGroove.Requests;
using Microsoft.EntityFrameworkCore;

namespace APIGroove.Service
{
    public class ReportsService : IReportsService
    {
        private readonly ApplicationDbContext _context;

        public ReportsService(ApplicationDbContext context)
        {
            _context = context;
        }

        private static (DateTime start, DateTime endExclusive) NormalizeRange(DateTime startDate, DateTime endDate)
        {
            var start = startDate.Date;
            var endExclusive = endDate.Date.AddDays(1);
            if (endExclusive <= start)
                endExclusive = start.AddDays(1);
            return (start, endExclusive);
        }

        private static string FullName(string? familia, string? name, string? patronymic) =>
            string.Join(" ", new[] { familia, name, patronymic }.Where(s => !string.IsNullOrWhiteSpace(s)));

        public async Task<FinanceReportDto> GetFinanceReportAsync(
            DateTime startDate,
            DateTime endDate,
            int? hallId = null,
            string granularity = "day")
        {
            var (start, endExclusive) = NormalizeRange(startDate, endDate);

            var purchases = await _context.Purchases
                .AsNoTracking()
                .Include(p => p.User)
                .Include(p => p.Sostav).ThenInclude(s => s.Abonement).ThenInclude(a => a!.Type)
                .Where(p => p.Date_purchase >= start && p.Date_purchase < endExclusive
                            && p.Status != MembershipStatus.Cancelled)
                .ToListAsync();

            var rentalsQuery = _context.ArendaHalls
                .AsNoTracking()
                .Include(a => a.User)
                .Include(a => a.Hall)
                .Where(a => a.Date_arenda >= start && a.Date_arenda < endExclusive
                            && a.Status != HallRentalStatus.Cancelled);

            if (hallId.HasValue)
                rentalsQuery = rentalsQuery.Where(a => a.Id_hall == hallId.Value);

            var rentals = await rentalsQuery.ToListAsync();

            var abonementRevenue = purchases.Sum(p => (decimal)p.Summa);
            var rentalRevenue = rentals.Sum(r => (decimal)r.Sum);
            var totalRevenue = abonementRevenue + rentalRevenue;

            var soldLines = purchases.SelectMany(p => p.Sostav).ToList();
            var soldCount = soldLines.Sum(s => s.Kol);
            var trialCount = soldLines.Where(s => s.Abonement?.IsTrial == true).Sum(s => s.Kol);
            var paidCount = soldCount - trialCount;

            var rentalCount = rentals.Count;
            var rentalAvg = rentalCount > 0 ? rentalRevenue / rentalCount : 0;

            var purchasePoints = purchases
                .GroupBy(p => BucketStart(p.Date_purchase, granularity))
                .Select(g => new { Start = g.Key, Amount = g.Sum(x => (decimal)x.Summa), Count = g.Count() })
                .ToList();

            var rentalPoints = rentals
                .GroupBy(r => BucketStart(r.Date_arenda, granularity))
                .Select(g => new { Start = g.Key, Amount = g.Sum(x => (decimal)x.Sum), Count = g.Count() })
                .ToList();

            var allBucketStarts = purchasePoints.Select(p => p.Start)
                .Union(rentalPoints.Select(r => r.Start))
                .OrderBy(d => d)
                .ToList();

            var revenueTrend = allBucketStarts.Select(bs =>
            {
                var pAmt = purchasePoints.FirstOrDefault(x => x.Start == bs)?.Amount ?? 0;
                var rAmt = rentalPoints.FirstOrDefault(x => x.Start == bs)?.Amount ?? 0;
                return new ReportPeriodPointDto
                {
                    Label = FormatLabel(bs, granularity),
                    PeriodStart = bs,
                    Amount = pAmt + rAmt,
                    Count = (purchasePoints.FirstOrDefault(x => x.Start == bs)?.Count ?? 0)
                            + (rentalPoints.FirstOrDefault(x => x.Start == bs)?.Count ?? 0)
                };
            }).ToList();

            var monthlyRevenue = BuildMonthlyPoints(purchases, rentals, start, endExclusive);

            decimal cumulative = 0;
            var cumulativeRevenue = revenueTrend.Select(pt =>
            {
                cumulative += pt.Amount;
                return new ReportPeriodPointDto
                {
                    Label = pt.Label,
                    PeriodStart = pt.PeriodStart,
                    Amount = cumulative,
                    Count = pt.Count
                };
            }).ToList();

            var topAbonements = soldLines
                .GroupBy(s => new { s.Id_abonement, Name = s.Abonement?.Name_abonement ?? "—" })
                .Select(g => new ReportNamedCountDto
                {
                    Id = g.Key.Id_abonement,
                    Name = g.Key.Name,
                    Count = g.Sum(x => x.Kol),
                    Amount = g.Sum(x => (x.Abonement?.Price ?? 0) * x.Kol)
                })
                .OrderByDescending(x => x.Count)
                .Take(5)
                .ToList();

            var byDirection = soldLines
                .GroupBy(s => s.Abonement?.Type?.Name_type ?? "Без направления")
                .Select(g => new ReportNamedCountDto
                {
                    Name = g.Key,
                    Count = g.Sum(x => x.Kol),
                    Amount = g.Sum(x => (x.Abonement?.Price ?? 0) * x.Kol)
                })
                .OrderByDescending(x => x.Count)
                .ToList();

            var transactions = new List<ReportTransactionDto>();
            transactions.AddRange(purchases.Select(p => new ReportTransactionDto
            {
                Type = "Purchase",
                Id = p.Id_purchase,
                Date = p.Date_purchase,
                Amount = p.Summa,
                ClientName = FullName(p.User?.Familia_user, p.User?.Name_user, p.User?.Patronymic),
                Description = string.Join(", ", p.Sostav.Select(s => $"{s.Abonement?.Name_abonement} x{s.Kol}")),
                Status = p.Status ?? MembershipStatus.Active
            }));
            transactions.AddRange(rentals.Select(r => new ReportTransactionDto
            {
                Type = "Rental",
                Id = r.Id_arenda,
                Date = r.Date_arenda,
                Amount = r.Sum,
                ClientName = FullName(r.User?.Familia_user, r.User?.Name_user, r.User?.Patronymic),
                Description = $"Аренда зала {r.Hall?.Number_hall}",
                Status = r.Status
            }));

            var recent = transactions.OrderByDescending(t => t.Date).Take(50).ToList();

            return new FinanceReportDto
            {
                TotalRevenue = totalRevenue,
                AbonementRevenue = abonementRevenue,
                RentalRevenue = rentalRevenue,
                SoldAbonementsCount = soldCount,
                TrialAbonementsCount = trialCount,
                PaidAbonementsCount = paidCount,
                RentalCount = rentalCount,
                RentalAverageCheck = rentalAvg,
                RevenueTrend = revenueTrend,
                MonthlyRevenue = monthlyRevenue,
                CumulativeRevenue = cumulativeRevenue,
                RevenueShare = new List<ReportNamedCountDto>
                {
                    new() { Name = "Абонементы", Amount = abonementRevenue, Count = soldCount },
                    new() { Name = "Аренда залов", Amount = rentalRevenue, Count = rentalCount }
                },
                TopAbonements = topAbonements,
                AbonementsByDirection = byDirection,
                RecentTransactions = recent
            };
        }

        public async Task<TrainerReportDto> GetTrainerReportAsync(
            DateTime startDate,
            DateTime endDate,
            int? trainerId = null,
            int? hallId = null)
        {
            var (start, endExclusive) = NormalizeRange(startDate, endDate);
            var now = DateTime.Now;
            var weeks = Math.Max(1, (endExclusive - start).TotalDays / 7.0);

            var trainersQuery = _context.Users
                .AsNoTracking()
                .Where(u => u.Role == "Trainer");

            if (trainerId.HasValue)
                trainersQuery = trainersQuery.Where(u => u.Id_user == trainerId.Value);

            var trainers = await trainersQuery.OrderBy(u => u.Familia_user).ThenBy(u => u.Name_user).ToListAsync();
            var trainerIds = trainers.Select(t => t.Id_user).ToList();

            var groupClasses = await _context.GroupClasses
                .AsNoTracking()
                .Where(g => trainerIds.Contains(g.Id_user)
                            && g.Status == ScheduleStatus.Published
                            && g.DateTime_start >= start && g.DateTime_start < endExclusive
                            && g.DateTime_start <= now)
                .Where(g => !hallId.HasValue || g.Id_hall == hallId.Value)
                .Select(g => new { g.Id_user, g.Id_group_class, g.DateTime_start })
                .ToListAsync();

            var personalClasses = await _context.PersClasses
                .AsNoTracking()
                .Where(p => trainerIds.Contains(p.Id_user_trainer)
                            && p.Status == ScheduleStatus.Published
                            && p.Id_user != null
                            && p.Date_pers_class >= start && p.Date_pers_class < endExclusive
                            && p.Date_pers_class <= now)
                .Where(p => !hallId.HasValue || p.Id_hall == hallId.Value)
                .Select(p => new { p.Id_user_trainer, p.Id_user, p.Date_pers_class })
                .ToListAsync();

            var groupClassIds = groupClasses.Select(g => g.Id_group_class).ToList();
            var registryRows = groupClassIds.Count == 0
                ? new List<RegistryList>()
                : await _context.RegistryLists
                    .AsNoTracking()
                    .Where(r =>
                        groupClassIds.Contains(r.Id_class) &&
                        r.Status == RegistryListStatus.Active)
                    .ToListAsync();

            var rows = new List<TrainerReportRowDto>();
            foreach (var t in trainers)
            {
                var tid = t.Id_user;
                var gc = groupClasses.Where(g => g.Id_user == tid).ToList();
                var pc = personalClasses.Where(p => p.Id_user_trainer == tid).ToList();
                var gcIds = gc.Select(g => g.Id_group_class).ToHashSet();
                var groupRegs = registryRows.Count(r => gcIds.Contains(r.Id_class));
                var uniqueClients = gcIds.SelectMany(id => registryRows.Where(r => r.Id_class == id).Select(r => r.Id_user))
                    .Concat(pc.Where(p => p.Id_user.HasValue).Select(p => p.Id_user!.Value))
                    .Distinct()
                    .Count();

                var total = gc.Count + pc.Count;
                rows.Add(new TrainerReportRowDto
                {
                    TrainerId = tid,
                    TrainerName = FullName(t.Familia_user, t.Name_user, t.Patronymic),
                    GroupClassesCount = gc.Count,
                    PersonalClassesCount = pc.Count,
                    TotalClassesCount = total,
                    GroupRegistrationsCount = groupRegs,
                    UniqueClientsCount = uniqueClients,
                    ClassesPerWeek = Math.Round(total / weeks, 1)
                });
            }

            var weeklyLoad = new List<ReportPeriodPointDto>();
            if (trainerId.HasValue)
            {
                var tid = trainerId.Value;
                var cursor = start;
                while (cursor < endExclusive)
                {
                    var weekEnd = cursor.AddDays(7);
                    if (weekEnd > endExclusive) weekEnd = endExclusive;
                    var count = groupClasses.Count(g => g.Id_user == tid && g.DateTime_start >= cursor && g.DateTime_start < weekEnd)
                              + personalClasses.Count(p => p.Id_user_trainer == tid && p.Date_pers_class >= cursor && p.Date_pers_class < weekEnd);
                    weeklyLoad.Add(new ReportPeriodPointDto
                    {
                        Label = $"{cursor:dd.MM}–{weekEnd.AddDays(-1):dd.MM}",
                        PeriodStart = cursor,
                        Count = count,
                        Amount = count
                    });
                    cursor = weekEnd;
                }
            }

            return new TrainerReportDto
            {
                Trainers = rows.OrderByDescending(r => r.TotalClassesCount).ToList(),
                TrainerWeeklyLoad = weeklyLoad
            };
        }

        public async Task<AttendanceReportDto> GetAttendanceReportAsync(
            DateTime startDate,
            DateTime endDate,
            int? trainerId = null,
            int? hallId = null,
            int? typeId = null,
            string? clientSearch = null,
            int churnDays = 30)
        {
            var (start, endExclusive) = NormalizeRange(startDate, endDate);
            var now = DateTime.Now;

            var groupClassesQuery = _context.GroupClasses
                .AsNoTracking()
                .Include(g => g.Type)
                .Where(g => g.Status == ScheduleStatus.Published
                            && g.DateTime_start >= start && g.DateTime_start < endExclusive);

            if (trainerId.HasValue)
                groupClassesQuery = groupClassesQuery.Where(g => g.Id_user == trainerId.Value);
            if (hallId.HasValue)
                groupClassesQuery = groupClassesQuery.Where(g => g.Id_hall == hallId.Value);
            if (typeId.HasValue)
                groupClassesQuery = groupClassesQuery.Where(g => g.Id_type == typeId.Value);

            var groupClasses = await groupClassesQuery.ToListAsync();
            var groupClassIds = groupClasses.Select(g => g.Id_group_class).ToList();

            var registries = groupClassIds.Count == 0
                ? new List<RegistryList>()
                : await _context.RegistryLists
                    .AsNoTracking()
                    .Include(r => r.User)
                    .Where(r =>
                        groupClassIds.Contains(r.Id_class) &&
                        r.Status == RegistryListStatus.Active)
                    .ToListAsync();

            var personalQuery = _context.PersClasses
                .AsNoTracking()
                .Include(p => p.Type)
                .Include(p => p.User)
                .Where(p => p.Status == ScheduleStatus.Published
                            && p.Id_user != null
                            && p.Date_pers_class >= start && p.Date_pers_class < endExclusive);

            if (trainerId.HasValue)
                personalQuery = personalQuery.Where(p => p.Id_user_trainer == trainerId.Value);
            if (hallId.HasValue)
                personalQuery = personalQuery.Where(p => p.Id_hall == hallId.Value);
            if (typeId.HasValue)
                personalQuery = personalQuery.Where(p => p.Id_type == typeId.Value);

            var personalClasses = await personalQuery.ToListAsync();

            var totalGroupRegistrations = registries.Count;
            var personalRegistrationsCount = personalClasses.Count;
            var uniqueClients = registries.Select(r => r.Id_user)
                .Concat(personalClasses.Select(p => p.Id_user!.Value))
                .Distinct()
                .Count();

            var cancellationsCount = groupClassIds.Count == 0
                ? 0
                : await _context.RegistryLists
                    .AsNoTracking()
                    .CountAsync(r =>
                        r.Status == RegistryListStatus.Cancelled
                        && r.Date_cancelled >= start
                        && r.Date_cancelled < endExclusive
                        && groupClassIds.Contains(r.Id_class));

            var absentGroup = registries.Count(r => r.Attendance == "Absent");
            var absentPersonal = personalClasses.Count(p => p.Attendance == "Absent");
            var absentVisitsCount = absentGroup + absentPersonal;
            var cancellationCount = cancellationsCount + absentVisitsCount;

            var fillRates = new List<double>();
            foreach (var gc in groupClasses)
            {
                if (gc.Max_capacity <= 0) continue;
                var registered = registries.Count(r => r.Id_class == gc.Id_group_class);
                fillRates.Add(100.0 * registered / gc.Max_capacity);
            }
            var avgFill = fillRates.Count > 0 ? fillRates.Average() : 0;

            var classById = groupClasses.ToDictionary(g => g.Id_group_class);
            var dowCounts = new Dictionary<DayOfWeek, int>();
            foreach (var r in registries.Where(r => classById.ContainsKey(r.Id_class)))
            {
                var dow = classById[r.Id_class].DateTime_start.DayOfWeek;
                dowCounts[dow] = dowCounts.GetValueOrDefault(dow) + 1;
            }
            foreach (var p in personalClasses)
            {
                var dow = p.Date_pers_class.DayOfWeek;
                dowCounts[dow] = dowCounts.GetValueOrDefault(dow) + 1;
            }
            var visitsByDow = dowCounts
                .OrderBy(kv => (int)kv.Key)
                .Select(kv => new ReportPeriodPointDto
                {
                    Label = DayOfWeekRu(kv.Key),
                    Count = kv.Value
                })
                .ToList();

            var byDirection = registries
                .Where(r => classById.ContainsKey(r.Id_class))
                .GroupBy(r => classById[r.Id_class].Type?.Name_type ?? "—")
                .Select(g => new ReportNamedCountDto { Name = g.Key, Count = g.Count() })
                .Concat(personalClasses.GroupBy(p => p.Type?.Name_type ?? "—")
                    .Select(g => new ReportNamedCountDto { Name = g.Key, Count = g.Count() }))
                .GroupBy(x => x.Name)
                .Select(g => new ReportNamedCountDto { Name = g.Key, Count = g.Sum(x => x.Count) })
                .OrderByDescending(x => x.Count)
                .ToList();

            var topClasses = groupClasses
                .Select(g => new
                {
                    g.Id_group_class,
                    Label = $"{g.Type?.Name_type ?? "—"} {g.DateTime_start:dd.MM HH:mm}",
                    Count = registries.Count(r => r.Id_class == g.Id_group_class)
                })
                .Where(x => x.Count > 0)
                .OrderByDescending(x => x.Count)
                .Take(5)
                .Select(x => new ReportNamedCountDto { Name = x.Label, Count = x.Count })
                .ToList();

            var monthlyDict = new Dictionary<DateTime, int>();
            foreach (var r in registries.Where(r => classById.ContainsKey(r.Id_class)))
            {
                var dt = classById[r.Id_class].DateTime_start;
                var m = new DateTime(dt.Year, dt.Month, 1);
                monthlyDict[m] = monthlyDict.GetValueOrDefault(m) + 1;
            }
            foreach (var p in personalClasses)
            {
                var m = new DateTime(p.Date_pers_class.Year, p.Date_pers_class.Month, 1);
                monthlyDict[m] = monthlyDict.GetValueOrDefault(m) + 1;
            }

            var monthlyAttendanceTrend = monthlyDict
                .OrderBy(kv => kv.Key)
                .Select(kv => new ReportPeriodPointDto
                {
                    Label = kv.Key.ToString("MMM yyyy", CultureInfo.GetCultureInfo("ru-RU")),
                    PeriodStart = kv.Key,
                    Count = kv.Value
                })
                .ToList();

            var clientStats = new Dictionary<int, AttendanceClientRowDto>();
            foreach (var r in registries)
            {
                if (!clientStats.TryGetValue(r.Id_user, out var row))
                {
                    row = new AttendanceClientRowDto
                    {
                        UserId = r.Id_user,
                        FullName = FullName(r.User?.Familia_user, r.User?.Name_user, r.User?.Patronymic)
                    };
                    clientStats[r.Id_user] = row;
                }
                row.GroupVisits++;
                row.TotalVisits++;
                var classDate = classById[r.Id_class].DateTime_start;
                if (row.LastVisitDate == null || classDate > row.LastVisitDate)
                    row.LastVisitDate = classDate;
            }

            foreach (var p in personalClasses)
            {
                var uid = p.Id_user!.Value;
                if (!clientStats.TryGetValue(uid, out var row))
                {
                    row = new AttendanceClientRowDto
                    {
                        UserId = uid,
                        FullName = FullName(p.User?.Familia_user, p.User?.Name_user, p.User?.Patronymic)
                    };
                    clientStats[uid] = row;
                }
                row.PersonalVisits++;
                row.TotalVisits++;
                if (row.LastVisitDate == null || p.Date_pers_class > row.LastVisitDate)
                    row.LastVisitDate = p.Date_pers_class;
            }

            var clients = clientStats.Values.OrderByDescending(c => c.TotalVisits).ToList();
            if (!string.IsNullOrWhiteSpace(clientSearch))
            {
                var term = clientSearch.Trim().ToLower();
                clients = clients.Where(c => c.FullName.ToLower().Contains(term)).ToList();
            }

            var churnThreshold = now.Date.AddDays(-churnDays);
            var allClients = await _context.Users
                .AsNoTracking()
                .Where(u => u.Role == "Client")
                .Select(u => new { u.Id_user, u.Familia_user, u.Name_user, u.Patronymic })
                .ToListAsync();

            var lastVisits = await GetLastVisitDatesAsync();
            var churnRisk = new List<ChurnRiskClientDto>();
            foreach (var c in allClients)
            {
                if (!lastVisits.TryGetValue(c.Id_user, out var last) || last == null)
                    continue;
                if (last.Value.Date > churnThreshold) continue;
                churnRisk.Add(new ChurnRiskClientDto
                {
                    UserId = c.Id_user,
                    FullName = FullName(c.Familia_user, c.Name_user, c.Patronymic),
                    LastVisitDate = last,
                    DaysSinceLastVisit = (now.Date - last.Value.Date).Days
                });
            }
            churnRisk = churnRisk.OrderByDescending(c => c.DaysSinceLastVisit).Take(100).ToList();

            return new AttendanceReportDto
            {
                TotalGroupRegistrations = totalGroupRegistrations,
                PersonalRegistrationsCount = personalRegistrationsCount,
                UniqueClientsCount = uniqueClients,
                CancellationsCount = cancellationsCount,
                AbsentVisitsCount = absentVisitsCount,
                CancellationCount = cancellationCount,
                AverageFillRatePercent = Math.Round(avgFill, 1),
                VisitsByDayOfWeek = visitsByDow,
                VisitsByDirection = byDirection,
                TopPopularClasses = topClasses,
                MonthlyAttendanceTrend = monthlyAttendanceTrend,
                Clients = clients,
                ChurnRiskClients = churnRisk
            };
        }

        private async Task<Dictionary<int, DateTime?>> GetLastVisitDatesAsync()
        {
            var groupLast = await (
                from r in _context.RegistryLists.AsNoTracking()
                join g in _context.GroupClasses.AsNoTracking() on r.Id_class equals g.Id_group_class
                where r.Status == RegistryListStatus.Active
                group g.DateTime_start by r.Id_user into grp
                select new { UserId = grp.Key, Last = grp.Max() }
            ).ToListAsync();

            var persLast = await _context.PersClasses
                .AsNoTracking()
                .Where(p => p.Id_user != null && p.Status == ScheduleStatus.Published)
                .GroupBy(p => p.Id_user!.Value)
                .Select(g => new { UserId = g.Key, Last = g.Max(p => p.Date_pers_class) })
                .ToListAsync();

            var dict = new Dictionary<int, DateTime?>();
            foreach (var g in groupLast)
                dict[g.UserId] = g.Last;
            foreach (var p in persLast)
            {
                if (!dict.TryGetValue(p.UserId, out var existing) || existing == null || p.Last > existing)
                    dict[p.UserId] = p.Last;
            }
            return dict;
        }

        public async Task<byte[]> ExportFinanceCsvAsync(DateTime startDate, DateTime endDate, int? hallId = null)
        {
            var report = await GetFinanceReportAsync(startDate, endDate, hallId);
            var sb = new StringBuilder();
            sb.AppendLine("Показатель;Значение");
            sb.AppendLine($"Общий доход;{report.TotalRevenue}");
            sb.AppendLine($"Доход от абонементов;{report.AbonementRevenue}");
            sb.AppendLine($"Доход от аренды;{report.RentalRevenue}");
            sb.AppendLine();
            sb.AppendLine("Дата;Тип;Сумма;Клиент;Описание;Статус");
            foreach (var t in report.RecentTransactions)
                sb.AppendLine($"{t.Date:yyyy-MM-dd HH:mm};{t.Type};{t.Amount};{CsvEscape(t.ClientName)};{CsvEscape(t.Description)};{t.Status}");
            return Encoding.UTF8.GetBytes(sb.ToString());
        }

        public async Task<byte[]> ExportTrainerCsvAsync(DateTime startDate, DateTime endDate, int? trainerId = null)
        {
            var report = await GetTrainerReportAsync(startDate, endDate, trainerId);
            var sb = new StringBuilder();
            sb.AppendLine("Тренер;Групповые;Персональные;Всего;Записей на групповые;Уникальных клиентов;Занятий в неделю");
            foreach (var t in report.Trainers)
                sb.AppendLine($"{CsvEscape(t.TrainerName)};{t.GroupClassesCount};{t.PersonalClassesCount};{t.TotalClassesCount};{t.GroupRegistrationsCount};{t.UniqueClientsCount};{t.ClassesPerWeek}");
            return Encoding.UTF8.GetBytes(sb.ToString());
        }

        public async Task<byte[]> ExportAttendanceCsvAsync(DateTime startDate, DateTime endDate, int? trainerId = null, int? typeId = null)
        {
            var report = await GetAttendanceReportAsync(startDate, endDate, trainerId, null, typeId);
            var sb = new StringBuilder();
            sb.AppendLine("Показатель;Значение");
            sb.AppendLine($"Записей на групповые;{report.TotalGroupRegistrations}");
            sb.AppendLine($"Записей (персональные);{report.PersonalRegistrationsCount}");
            sb.AppendLine($"Отмены записей;{report.CancellationsCount}");
            sb.AppendLine($"Неявки;{report.AbsentVisitsCount}");
            sb.AppendLine($"Заполняемость %;{report.AverageFillRatePercent}");
            sb.AppendLine();
            sb.AppendLine("Клиент;Групповые;Персональные;Всего;Последнее посещение");
            foreach (var c in report.Clients)
                sb.AppendLine($"{CsvEscape(c.FullName)};{c.GroupVisits};{c.PersonalVisits};{c.TotalVisits};{c.LastVisitDate:yyyy-MM-dd}");
            return Encoding.UTF8.GetBytes(sb.ToString());
        }

        private static List<ReportPeriodPointDto> BuildMonthlyPoints(
            List<Model.Purchase> purchases,
            List<ArendaHall> rentals,
            DateTime start,
            DateTime endExclusive)
        {
            var months = new Dictionary<DateTime, decimal>();
            var cursor = new DateTime(start.Year, start.Month, 1);
            while (cursor < endExclusive)
            {
                months[cursor] = 0;
                cursor = cursor.AddMonths(1);
            }
            foreach (var p in purchases)
            {
                var m = new DateTime(p.Date_purchase.Year, p.Date_purchase.Month, 1);
                if (months.ContainsKey(m)) months[m] += p.Summa;
            }
            foreach (var r in rentals)
            {
                var m = new DateTime(r.Date_arenda.Year, r.Date_arenda.Month, 1);
                if (months.ContainsKey(m)) months[m] += r.Sum;
            }
            return months.OrderBy(kv => kv.Key).Select(kv => new ReportPeriodPointDto
            {
                Label = kv.Key.ToString("MMM yyyy", CultureInfo.GetCultureInfo("ru-RU")),
                PeriodStart = kv.Key,
                Amount = kv.Value
            }).ToList();
        }

        private static DateTime BucketStart(DateTime date, string granularity)
        {
            return granularity.ToLowerInvariant() switch
            {
                "week" => date.Date.AddDays(-(int)date.DayOfWeek + (int)DayOfWeek.Monday),
                "month" => new DateTime(date.Year, date.Month, 1),
                _ => date.Date
            };
        }

        private static string FormatLabel(DateTime date, string granularity) =>
            granularity.ToLowerInvariant() switch
            {
                "week" => $"{date:dd.MM}",
                "month" => date.ToString("MMM yyyy", CultureInfo.GetCultureInfo("ru-RU")),
                _ => date.ToString("dd.MM", CultureInfo.InvariantCulture)
            };

        private static string DayOfWeekRu(DayOfWeek dow) => dow switch
        {
            DayOfWeek.Monday => "Пн",
            DayOfWeek.Tuesday => "Вт",
            DayOfWeek.Wednesday => "Ср",
            DayOfWeek.Thursday => "Чт",
            DayOfWeek.Friday => "Пт",
            DayOfWeek.Saturday => "Сб",
            DayOfWeek.Sunday => "Вс",
            _ => dow.ToString()
        };

        private static int DowOrder(string label) => label switch
        {
            "Пн" => 1, "Вт" => 2, "Ср" => 3, "Чт" => 4, "Пт" => 5, "Сб" => 6, "Вс" => 7,
            _ => 0
        };

        private static string CsvEscape(string value)
        {
            if (value.Contains(';') || value.Contains('"') || value.Contains('\n'))
                return $"\"{value.Replace("\"", "\"\"")}\"";
            return value;
        }
    }
}
