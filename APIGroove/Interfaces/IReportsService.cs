using APIGroove.Requests;

namespace APIGroove.Interfaces
{
    public interface IReportsService
    {
        Task<FinanceReportDto> GetFinanceReportAsync(
            DateTime startDate,
            DateTime endDate,
            int? hallId = null,
            string granularity = "day");

        Task<TrainerReportDto> GetTrainerReportAsync(
            DateTime startDate,
            DateTime endDate,
            int? trainerId = null,
            int? hallId = null);

        Task<AttendanceReportDto> GetAttendanceReportAsync(
            DateTime startDate,
            DateTime endDate,
            int? trainerId = null,
            int? hallId = null,
            int? typeId = null,
            string? clientSearch = null,
            int churnDays = 30);

        Task<byte[]> ExportFinanceCsvAsync(DateTime startDate, DateTime endDate, int? hallId = null);
        Task<byte[]> ExportTrainerCsvAsync(DateTime startDate, DateTime endDate, int? trainerId = null);
        Task<byte[]> ExportAttendanceCsvAsync(DateTime startDate, DateTime endDate, int? trainerId = null, int? typeId = null);
    }

}
