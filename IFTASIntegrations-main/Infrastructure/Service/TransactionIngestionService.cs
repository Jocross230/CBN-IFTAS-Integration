using IFTASIntegration.Application.Command;
using IFTASIntegration.Application.Query;
using IFTASIntegration.Infrastructure.Data;
//using IFTASIntegration.Interface;
using Microsoft.EntityFrameworkCore;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System.Data;
using System.Globalization;

namespace IFTASIntegration.Infrastructure.Service
{
    public class TransactionIngestionService
    {
        private readonly ReportDbContext _db;
       // private readonly IBankApiClient _bankApi;
        private readonly string _oracleConnectionString;
        private readonly ILogger<TransactionIngestionWorker> _logger;


        public TransactionIngestionService(ILogger<TransactionIngestionWorker> logger,
            ReportDbContext db,
           // IBankApiClient bankApi,
            IConfiguration configuration)
        {
            _logger = logger;
            _db = db;
           //_bankApi = bankApi;
            _oracleConnectionString = configuration.GetConnectionString("OracleConnection")
                ?? throw new ArgumentNullException("Oracle connection string is missing in appsettings.json");
        }

        //  Main ingestion method
        public async Task IngestAsync(
            DateTime start,
            DateTime end,
            CancellationToken ct)
        {
            
            await IngestSingleTransactionsAsync(start, end, ct);

           
        }

        // 🔵 ORACLE INGESTION
        private async Task IngestSingleTransactionsAsync(
     DateTime start,
     DateTime end,
     CancellationToken ct)
        {
            var startDate = start.ToString("ddMMMyyyy", CultureInfo.InvariantCulture).ToUpper();
            var endDate = end.ToString("ddMMMyyyy", CultureInfo.InvariantCulture).ToUpper();

            var reports = new List<TransactionReport>();
            var checkpoints = new List<IngestionCheckpoint>();

            await using var conn = new OracleConnection(_oracleConnectionString);
            await conn.OpenAsync(ct);

            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "midwareusr.iftas_tra";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("sta_date", OracleDbType.Varchar2, startDate, ParameterDirection.Input);
            cmd.Parameters.Add("end_date", OracleDbType.Varchar2, endDate, ParameterDirection.Input);
            cmd.Parameters.Add("sing_tra", OracleDbType.RefCursor, ParameterDirection.Output);

            await cmd.ExecuteNonQueryAsync(ct);

            await using var reader = ((OracleRefCursor)cmd.Parameters["sing_tra"].Value).GetDataReader();

            // Track columns for safety
            var existingColumns = new HashSet<string>(
                Enumerable.Range(0, reader.FieldCount)
                          .Select(i => reader.GetName(i).ToUpperInvariant())
            );

            var rowCount = 0;

            while (await reader.ReadAsync(ct))
            {
                rowCount++;

                var accountNumber = existingColumns.Contains("ACCOUNT_NUMBER")
                    ? reader["ACCOUNT_NUMBER"]?.ToString() ?? string.Empty
                    : string.Empty;

                var transactionId = existingColumns.Contains("TRANSACTION_ID")
                    ? reader["TRANSACTION_ID"]?.ToString() ?? string.Empty
                    : string.Empty;

                var thirdPartyBank = existingColumns.Contains("THIRD_PARTY_BANK")
                    ? reader["THIRD_PARTY_BANK"]?.ToString()?.Trim()
                    : string.Empty;
                var THIRDPARTYPLATFORM = existingColumns.Contains("THIRD_PARTY_BANK")
                    ? reader["THIRD_PARTY_BANK"]?.ToString()?.Trim()
                    : string.Empty;

                var report = new TransactionReport
                {
                    Id = Guid.NewGuid(),
                    Transaction_ID = transactionId,
                    ACCOUNT_NUMBER = accountNumber,
                    TRANSACTION_DATE = existingColumns.Contains("TRANSACTION_DATE") && reader["TRANSACTION_DATE"] != DBNull.Value
                        ? Convert.ToDateTime(reader["TRANSACTION_DATE"])
                        : DateTime.UtcNow,
                    TRANSACTION_AMOUNT = existingColumns.Contains("TRANSACTION_AMOUNT") && reader["TRANSACTION_AMOUNT"] != DBNull.Value
                        ? Convert.ToDecimal(reader["TRANSACTION_AMOUNT"])
                        : 0m,
                    TRANSACTION_DESCRIPTION = existingColumns.Contains("TRANSACTION_DESCRIPTION")
                        ? reader["TRANSACTION_DESCRIPTION"]?.ToString()
                        : string.Empty,
                    TRANSACTION_TYPE = existingColumns.Contains("TRANSACTION_TYPE")
                        ? reader["TRANSACTION_TYPE"]?.ToString()
                        : string.Empty,
                    PAYMENT_MODE = existingColumns.Contains("PAYMENT_MODE")
                        ? reader["PAYMENT_MODE"]?.ToString()
                        : string.Empty,
                    CONVERSION_RATE = existingColumns.Contains("CONVERSION_RATE") && reader["CONVERSION_RATE"] != DBNull.Value
                        ? Convert.ToDecimal(reader["CONVERSION_RATE"])
                        : 1m,
                    THIRD_PARTY_NAME = existingColumns.Contains("THIRD_PARTY_NAME")
                        ? reader["THIRD_PARTY_NAME"]?.ToString()
                        : string.Empty,
                    THIRD_PARTY_ACCOUNT = existingColumns.Contains("THIRD_PARTY_ACCOUNT")
                        ? reader["THIRD_PARTY_ACCOUNT"]?.ToString()
                        : string.Empty,
                    THIRD_PARTY_BANK = thirdPartyBank,
                    THIRD_PARTY_PLATFORM = THIRDPARTYPLATFORM,/*existingColumns.Contains("THIRD_PARTY_PLATFORM")
                        ? reader["THIRD_PARTY_PLATFORM"]?.ToString()
                        : string.Empty,*/
                    THIRD_PARTY_TRANSACTION_ID = existingColumns.Contains("THIRD_PARTY_TRANSACTION_ID")
                        ? reader["THIRD_PARTY_TRANSACTION_ID"]?.ToString()
                        : string.Empty,
                    BRANCH_SORT_CODE = existingColumns.Contains("BRANCH_SORT_CODE")
                        ? reader["BRANCH_SORT_CODE"]?.ToString()
                        : string.Empty,
                    Channel = "IFTAS_Transaction",
                    Status = string.Equals(thirdPartyBank, "STB", StringComparison.OrdinalIgnoreCase) ||
         string.Equals(THIRDPARTYPLATFORM, "REMITA", StringComparison.OrdinalIgnoreCase)
    ? "CONFIRMED"
    : "PENDING",
                    CreatedAt = DateTime.UtcNow
                };

                reports.Add(report);

                checkpoints.Add(new IngestionCheckpoint
                {
                    Source = "IFTAS_Transaction",
                    TransactionId = transactionId,
                    CreatedAt = DateTime.UtcNow
                });
            }

            // ✅ After loop: check row count and save all at once
            if (rowCount == 0)
            {
                _logger.LogWarning("IFTAS ingestion returned no rows between {Start} and {End}", startDate, endDate);
                return;
            }

            if (reports.Any())
            {
                await _db.TransactionReport.AddRangeAsync(reports, ct);
               // await _db.IngestionCheckpoints.AddRangeAsync(checkpoints, ct);
                await _db.SaveChangesAsync(ct);
            }

            _logger.LogInformation("IFTAS ingestion completed. Read {RowCount} rows, saved {SavedCount} transactions", rowCount, reports.Count);
        }




    }
}
