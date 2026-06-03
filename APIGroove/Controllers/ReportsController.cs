using APIGroove.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace APIGroove.Controllers
{
    [ApiController]
    [Route("api/reports")]
    [Authorize(Roles = "Admin")]
    public class ReportsController : ControllerBase
    {
        private readonly IReportsService _reportsService;

        public ReportsController(IReportsService reportsService)
        {
            _reportsService = reportsService;
        }

        [HttpGet("finance")]
        public async Task<IActionResult> GetFinance(
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate,
            [FromQuery] int? hallId = null,
            [FromQuery] string granularity = "day")
        {
            if (endDate < startDate)
                return BadRequest("endDate must be >= startDate");
            var report = await _reportsService.GetFinanceReportAsync(startDate, endDate, hallId, granularity);
            return Ok(report);
        }

        [HttpGet("trainers")]
        public async Task<IActionResult> GetTrainers(
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate,
            [FromQuery] int? trainerId = null,
            [FromQuery] int? hallId = null)
        {
            if (endDate < startDate)
                return BadRequest("endDate must be >= startDate");
            var report = await _reportsService.GetTrainerReportAsync(startDate, endDate, trainerId, hallId);
            return Ok(report);
        }

        [HttpGet("attendance")]
        public async Task<IActionResult> GetAttendance(
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate,
            [FromQuery] int? trainerId = null,
            [FromQuery] int? hallId = null,
            [FromQuery] int? typeId = null,
            [FromQuery] string? clientSearch = null,
            [FromQuery] int churnDays = 30)
        {
            if (endDate < startDate)
                return BadRequest("endDate must be >= startDate");
            var report = await _reportsService.GetAttendanceReportAsync(
                startDate, endDate, trainerId, hallId, typeId, clientSearch, churnDays);
            return Ok(report);
        }

        [HttpGet("finance/export")]
        public async Task<IActionResult> ExportFinance(
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate,
            [FromQuery] int? hallId = null)
        {
            var bytes = await _reportsService.ExportFinanceCsvAsync(startDate, endDate, hallId);
            return File(bytes, "text/csv; charset=utf-8", $"finance_{startDate:yyyyMMdd}_{endDate:yyyyMMdd}.csv");
        }

        [HttpGet("trainers/export")]
        public async Task<IActionResult> ExportTrainers(
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate,
            [FromQuery] int? trainerId = null)
        {
            var bytes = await _reportsService.ExportTrainerCsvAsync(startDate, endDate, trainerId);
            return File(bytes, "text/csv; charset=utf-8", $"trainers_{startDate:yyyyMMdd}_{endDate:yyyyMMdd}.csv");
        }

        [HttpGet("attendance/export")]
        public async Task<IActionResult> ExportAttendance(
            [FromQuery] DateTime startDate,
            [FromQuery] DateTime endDate,
            [FromQuery] int? trainerId = null,
            [FromQuery] int? typeId = null)
        {
            var bytes = await _reportsService.ExportAttendanceCsvAsync(startDate, endDate, trainerId, typeId);
            return File(bytes, "text/csv; charset=utf-8", $"attendance_{startDate:yyyyMMdd}_{endDate:yyyyMMdd}.csv");
        }
    }
}
