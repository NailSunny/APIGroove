namespace APIGroove.Requests
{
    public class ReportPeriodPointDto
    {
        public string Label { get; set; } = "";
        public DateTime PeriodStart { get; set; }
        public decimal Amount { get; set; }
        public int Count { get; set; }
    }

    public class ReportNamedCountDto
    {
        public string Name { get; set; } = "";
        public int? Id { get; set; }
        public int Count { get; set; }
        public decimal Amount { get; set; }
    }

    public class ReportTransactionDto
    {
        public string Type { get; set; } = "";
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public decimal Amount { get; set; }
        public string ClientName { get; set; } = "";
        public string Description { get; set; } = "";
        public string Status { get; set; } = "";
    }

    public class FinanceReportDto
    {
        public decimal TotalRevenue { get; set; }
        public decimal AbonementRevenue { get; set; }
        public decimal RentalRevenue { get; set; }
        public int SoldAbonementsCount { get; set; }
        public int TrialAbonementsCount { get; set; }
        public int PaidAbonementsCount { get; set; }
        public int RentalCount { get; set; }
        public decimal RentalAverageCheck { get; set; }
        public List<ReportPeriodPointDto> RevenueTrend { get; set; } = new();
        public List<ReportPeriodPointDto> MonthlyRevenue { get; set; } = new();
        public List<ReportPeriodPointDto> CumulativeRevenue { get; set; } = new();
        public List<ReportNamedCountDto> RevenueShare { get; set; } = new();
        public List<ReportNamedCountDto> TopAbonements { get; set; } = new();
        public List<ReportNamedCountDto> AbonementsByDirection { get; set; } = new();
        public List<ReportTransactionDto> RecentTransactions { get; set; } = new();
    }

    public class TrainerReportRowDto
    {
        public int TrainerId { get; set; }
        public string TrainerName { get; set; } = "";
        public int GroupClassesCount { get; set; }
        public int PersonalClassesCount { get; set; }
        public int TotalClassesCount { get; set; }
        public int GroupRegistrationsCount { get; set; }
        public int UniqueClientsCount { get; set; }
        public double ClassesPerWeek { get; set; }
    }

    public class TrainerReportDto
    {
        public List<TrainerReportRowDto> Trainers { get; set; } = new();
        public List<ReportPeriodPointDto> TrainerWeeklyLoad { get; set; } = new();
    }

    public class AttendanceClientRowDto
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = "";
        public int GroupVisits { get; set; }
        public int PersonalVisits { get; set; }
        public int TotalVisits { get; set; }
        public DateTime? LastVisitDate { get; set; }
    }

    public class ChurnRiskClientDto
    {
        public int UserId { get; set; }
        public string FullName { get; set; } = "";
        public DateTime? LastVisitDate { get; set; }
        public int DaysSinceLastVisit { get; set; }
    }

    public class AttendanceReportDto
    {
        public int TotalGroupRegistrations { get; set; }
        public int PersonalRegistrationsCount { get; set; }
        public int UniqueClientsCount { get; set; }
        /// <summary>Отменённые записи на групповые занятия за период.</summary>
        public int CancellationsCount { get; set; }
        /// <summary>Неявки (Attendance = Absent) на групповые и персональные.</summary>
        public int AbsentVisitsCount { get; set; }
        public int CancellationCount { get; set; }
        public double AverageFillRatePercent { get; set; }
        public List<ReportPeriodPointDto> VisitsByDayOfWeek { get; set; } = new();
        public List<ReportNamedCountDto> VisitsByDirection { get; set; } = new();
        public List<ReportNamedCountDto> TopPopularClasses { get; set; } = new();
        public List<ReportPeriodPointDto> MonthlyAttendanceTrend { get; set; } = new();
        public List<AttendanceClientRowDto> Clients { get; set; } = new();
        public List<ChurnRiskClientDto> ChurnRiskClients { get; set; } = new();
    }
}
