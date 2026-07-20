/*using DocumentFormat.OpenXml.Drawing;
using IFTASIntegration.Infrastructure.Service;
using Microsoft.AspNetCore.Mvc;
using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace IFTASIntegration.Api.Controllers
{
    [ApiController]
    [Route("api/reports")]
    public class ReportingTestController : ControllerBase
    {
        private readonly ReportingIngestionService _reportingService;
        private readonly ReportingExportService _exportService;
        private readonly CsvExportService _csvExportService;
        private readonly TransactionIngestionService _transactionIngestionService;
        private readonly TransactionConfirmationService _transactionConfirmationService;
        private readonly ILogger<ReportingTestController> _logger;

        public ReportingTestController(CsvExportService csvExportService, TransactionConfirmationService transactionConfirmationService,
            ReportingIngestionService reportingService,
            ReportingExportService exportService,
            TransactionIngestionService transactionIngestionService,
            ILogger<ReportingTestController> logger)
        {
            _transactionConfirmationService = transactionConfirmationService;
            _csvExportService = csvExportService;
            _reportingService = reportingService;
            _exportService = exportService;
            _transactionIngestionService = transactionIngestionService;
            _logger = logger;
        }

        /// <summary>
        /// Manually trigger cumulative report ingestion and export
        /// Example: GET /api/reports/ingest?start=2026-01-01&end=2026-01-31
        /// </summary>
        [HttpGet("account-details/ingest-all")]
        public async Task<IActionResult> IngestAllAccountDetailsAsync(
     [FromQuery] DateTime? start = null,
     [FromQuery] DateTime? end = null,
     CancellationToken ct = default)
        {
            var endTime = end ?? DateTime.UtcNow;
            var startTime = start ?? endTime.AddHours(-24); // default last 24h

            if (startTime > endTime)
                return BadRequest("Start date cannot be after end date.");

            _logger.LogInformation(
                "Manual Account Details ingestion started for period {Start} - {End}",
                startTime, endTime);

            try
            {
                // 1️⃣ Ingest both Active + Dormant/Closed via IngestAllAsync
                await _reportingService.IngestAllAsync(startTime, endTime);

                // 2️⃣ Export all reports (CSV ZIP) safely
                var outputFolder = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "Reports");
                var zipPath = await _exportService.ExportReportsAsync(outputFolder, ct);

                _logger.LogInformation(
                    "Account Details ingestion and export completed. ZIP path: {ZipPath}", zipPath);

                return Ok(new
                {
                    Message = "Account Details Active and Dormant/Closed ingested and exported successfully.",
                    Start = startTime,
                    End = endTime,
                    ZipFile = zipPath
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex,
                    "Account Details ingestion failed for period {Start} - {End}",
                    startTime, endTime);

                return StatusCode(500, new
                {
                    Message = "Account Details ingestion failed",
                    Details = ex.Message
                });
            }
        }
        [HttpPost("transactions/confirm")]
        public async Task<IActionResult> ConfirmTransactionsAsync(DateTime start,
    DateTime end, CancellationToken ct = default)
        {
            try
            {
                _logger.LogInformation("Manual transaction confirmation started...");

                await _transactionConfirmationService.ConfirmAsync(start, end, ct);

                _logger.LogInformation("Transaction confirmation completed successfully.");
                return Ok(new { Message = "Transaction confirmation completed." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while confirming transactions.");
                return StatusCode(500, new { Message = "Transaction confirmation failed.", Details = ex.Message });
            }
        }

        [HttpGet("ingest-transactions")]
        public async Task<IActionResult> IngestTransactionsAsync(
     [FromQuery] DateTime? start = null,
     [FromQuery] DateTime? end = null,
     CancellationToken ct = default)
        {
            var endTime = end ?? DateTime.UtcNow;
            var startTime = start ?? endTime.AddHours(-6);

            // 🔒 Validate date range
            if (startTime > endTime)
                return BadRequest("Start date cannot be after end date.");

            _logger.LogInformation(
                "Manual transaction ingestion requested for period {Start} - {End}",
                startTime,
                endTime);

            try
            {
                // 1️⃣ Ingest transactions
                await _transactionIngestionService.IngestAsync(startTime, endTime, ct);

                // 2️⃣ Export reports
                var outputFolder = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "Transactions");
                var zipPath = await _csvExportService.ExportTransactionReportAsync(
                    startTime,
                    endTime,
                    outputFolder,
                    includePending: false,
                    ct);

                return Ok(new
                {
                    Message = "Transaction ingestion completed successfully.",
                    Start = startTime,
                    End = endTime,
                    ZipFilePath = zipPath
                });
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning(
                    "Transaction ingestion cancelled for period {Start} - {End}",
                    startTime,
                    endTime);

                return StatusCode(499, "Request was cancelled.");
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Transaction ingestion failed for period {Start} - {End}",
                    startTime,
                    endTime);

                return StatusCode(500, new
                {
                    Message = "Transaction ingestion failed",
                    Details = ex.Message
                });
            }
        }



    }
}
*/