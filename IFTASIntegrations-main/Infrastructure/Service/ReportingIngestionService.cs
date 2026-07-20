using IFTASIntegration.Application.Command;
using IFTASIntegration.Application.Query;
using IFTASIntegration.Infrastructure.Data;
using IFTASIntegration.Infrastructure.Data.IFTASIntegration.Infrastructure.Data;
//using IFTASIntegration.Interface;
using Oracle.ManagedDataAccess.Client;
using Oracle.ManagedDataAccess.Types;
using System.Data;
using System.Globalization;
using Microsoft.EntityFrameworkCore;

namespace IFTASIntegration.Infrastructure.Service
{
    public class ReportingIngestionService
    {
        private readonly ReportingDbContext _db;
        private readonly ReportDbContext _dbs;
        private readonly string _oracleConnectionString;

        public ReportingIngestionService(
            ReportDbContext dbs,
            ReportingDbContext db,
            IConfiguration configuration)
        {
            _dbs = dbs;
            _db = db;
            _oracleConnectionString =
                configuration.GetConnectionString("OracleIFTAS")
                ?? throw new InvalidOperationException(
                    "OracleIFTAS connection string is missing");
        }

        public async Task IngestAllAsync(
            DateTime start,
            DateTime end,
            CancellationToken ct = default)
        {
            await IngestCumulativeAsync(start, end, ct);
            await IngestAccountDetailsAsync( ct);
            await IngestAccountDetailsDormantClosedAsync(start, ct);
        }
        #region Cumulative Report

        private async Task IngestCumulativeAsync(
    DateTime start,
    DateTime end,
    CancellationToken ct)
        {
            var startDate = start.ToString("ddMMMyyyy", CultureInfo.InvariantCulture).ToUpper();
            var endDate = end.ToString("ddMMMyyyy", CultureInfo.InvariantCulture).ToUpper();

            var results = new List<CumulativeReport>();
            var checkpoints = new List<IngestionCheckpoint>();

            await using var conn = new OracleConnection(_oracleConnectionString);
            await conn.OpenAsync(ct);

            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "midwareusr.iftas_cum";
            cmd.CommandType = CommandType.StoredProcedure;

            cmd.Parameters.Add("sta_date", OracleDbType.Varchar2, startDate, ParameterDirection.Input);
            cmd.Parameters.Add("end_date", OracleDbType.Varchar2, endDate, ParameterDirection.Input);
            cmd.Parameters.Add("cum_tra", OracleDbType.RefCursor, ParameterDirection.Output);

            await cmd.ExecuteNonQueryAsync(ct);

            using var reader = ((OracleRefCursor)cmd.Parameters["cum_tra"].Value).GetDataReader();

            var existingColumns = new HashSet<string>(
                Enumerable.Range(0, reader.FieldCount)
                          .Select(i => reader.GetName(i).ToUpperInvariant())
            );

            while (await reader.ReadAsync(ct))
            {
                var accountNumber = existingColumns.Contains("ACCOUNT_NUMBER")
                    ? reader["ACCOUNT_NUMBER"]?.ToString() ?? string.Empty
                    : string.Empty;

                var month = existingColumns.Contains("MONTH") && reader["MONTH"] != DBNull.Value
                    ? Convert.ToByte(reader["MONTH"])
                    : (byte)0;

                var year = existingColumns.Contains("YEAR") && reader["YEAR"] != DBNull.Value
                    ? Convert.ToInt32(reader["YEAR"])
                    : 0;

                // 🔐 Idempotency check via checkpoints
                var alreadyProcessed = await _dbs.IngestionCheckpoints.AnyAsync(
                    x => x.Source == "CUMULATIVE_REPORT" &&
                        x.TransactionId == null &&            // cumulative reports
                 x.AccountNumber == accountNumber &&   // we track AccountNumber
                 x.Month == month &&
                 x.Year == year,
                    ct);

                if (alreadyProcessed)
                    continue; // skip already ingested

                var report = new CumulativeReport
                {
                    AccountNumber = accountNumber,
                    DebitSum = existingColumns.Contains("DEBIT_SUM") && reader["DEBIT_SUM"] != DBNull.Value
                        ? Convert.ToDecimal(reader["DEBIT_SUM"])
                        : 0m,
                    CreditSum = existingColumns.Contains("CREDIT_SUM") && reader["CREDIT_SUM"] != DBNull.Value
                        ? Convert.ToDecimal(reader["CREDIT_SUM"])
                        : 0m,
                    Month = month,
                    Year = year,
                    CreatedAt = DateTime.UtcNow
                };

                results.Add(report);

                // Add checkpoint
                checkpoints.Add(new IngestionCheckpoint
                {
                    Source = "CUMULATIVE_REPORT",
                    TransactionId = null,
                    AccountNumber = accountNumber,
                    Month = month,
                    Year = year,
                    CreatedAt = DateTime.UtcNow
                });
            }

            if (results.Any())
            {
                await _db.CumulativeReport.AddRangeAsync(results, ct);
                //await _dbs.IngestionCheckpoints.AddRangeAsync(checkpoints, ct);
                await _db.SaveChangesAsync(ct);
            }
        }
        private async Task IngestAccountDetailsAsync(CancellationToken ct)
        {
            var results = new List<AccountDetailsActive>();
            var checkpoints = new List<IngestionCheckpoint>();

            await using var conn = new OracleConnection(_oracleConnectionString);
            await conn.OpenAsync(ct);

            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "midwareusr.iftas_act";
            cmd.CommandType = CommandType.StoredProcedure;

            // Only the output parameter
            cmd.Parameters.Add("act_casa", OracleDbType.RefCursor, ParameterDirection.Output);

            await cmd.ExecuteNonQueryAsync(ct);

            using var reader = ((OracleRefCursor)cmd.Parameters["act_casa"].Value).GetDataReader();

            var existingColumns = new HashSet<string>(
                Enumerable.Range(0, reader.FieldCount)
                          .Select(i => reader.GetName(i).ToUpperInvariant())
            );

            while (await reader.ReadAsync(ct))
            {
                var accountNumber = existingColumns.Contains("ACCOUNT_NUMBER")
                    ? reader["ACCOUNT_NUMBER"]?.ToString() ?? string.Empty
                    : string.Empty;

                if (string.IsNullOrWhiteSpace(accountNumber))
                    continue;

              /*  var alreadyProcessed = await _dbs.IngestionCheckpoints.AnyAsync(
                    x => x.Source == "AccountDetails_Active" && x.AccountNumber == accountNumber,
                    ct);*/

               /* if (alreadyProcessed)
                    continue;*/

                results.Add(new AccountDetailsActive
                {
                    AccountNumber = accountNumber,
                    AccountName = existingColumns.Contains("ACCOUNT_NAME") ? reader["ACCOUNT_NAME"]?.ToString() : string.Empty,
                    Currency = existingColumns.Contains("CURRENCY") ? reader["CURRENCY"]?.ToString() : string.Empty,
                    CustomerType = existingColumns.Contains("CUSTOMER_TYPE") ? reader["CUSTOMER_TYPE"]?.ToString() : string.Empty,
                    AccountType = existingColumns.Contains("ACCOUNT_TYPE") ? reader["ACCOUNT_TYPE"]?.ToString() : string.Empty,
                    CustomerInfo = existingColumns.Contains("CUSTOMER_INFO") ? reader["CUSTOMER_INFO"]?.ToString() : string.Empty,
                    AccountOpeningDate = existingColumns.Contains("ACCOUNT_OPENING_DATE") && reader["ACCOUNT_OPENING_DATE"] != DBNull.Value
                        ? Convert.ToDateTime(reader["ACCOUNT_OPENING_DATE"])
                        : DateTime.MinValue,
                    SortCode = existingColumns.Contains("SORT_CODE") ? reader["SORT_CODE"]?.ToString() : string.Empty,
                    BVN = existingColumns.Contains("BVN") ? reader["BVN"]?.ToString() : string.Empty,
                    CustomerEmail = existingColumns.Contains("CUSTOMER_EMAIL") ? reader["CUSTOMER_EMAIL"]?.ToString() : string.Empty,
                    Phone = existingColumns.Contains("PHONE") ? reader["PHONE"]?.ToString() : string.Empty,
                    Address = existingColumns.Contains("ADDRESS") ? reader["ADDRESS"]?.ToString() : string.Empty,
                    BankBranchCode = existingColumns.Contains("BRANCH_CODE") ? reader["BRANCH_CODE"]?.ToString() : string.Empty,
                    BranchState = existingColumns.Contains("BRANCH_STATE") ? reader["BRANCH_STATE"]?.ToString() : string.Empty,
                    BranchName = existingColumns.Contains("BRANCH_NAME") ? reader["BRANCH_NAME"]?.ToString() : string.Empty,
                    BranchAddress = existingColumns.Contains("BRANCH_ADDRESS") ? reader["BRANCH_ADDRESS"]?.ToString() : string.Empty,
                    CACType = existingColumns.Contains("CAC_TYPE") ? reader["CAC_TYPE"]?.ToString() : null,
                    CACNumber = existingColumns.Contains("CAC_NUMBER") ? reader["CAC_NUMBER"]?.ToString() : null,
                    TIN = existingColumns.Contains("TIN") ? reader["TIN"]?.ToString() : null,
                    NIN = existingColumns.Contains("NIN") ? reader["NIN"]?.ToString() : null,
                    SignatoryClass = existingColumns.Contains("SIGNATORY_CLASS") ? reader["SIGNATORY_CLASS"]?.ToString() : string.Empty
                });

                checkpoints.Add(new IngestionCheckpoint
                {
                    Source = "AccountDetails_Active",
                    TransactionId = null,
                    AccountNumber = accountNumber,
                    CreatedAt = DateTime.UtcNow
                });
            }

            if (results.Any())
            {
                await _db.AccountDetailsActive.AddRangeAsync(results, ct);
                await _db.SaveChangesAsync(ct);
            }
        }
        private async Task IngestAccountDetailsDormantClosedAsync(DateTime chkDate, CancellationToken ct)
        {
            // Format: ddMONyyyy, e.g., 25FEB2026
            var checkDateString = chkDate.ToString("ddMMMyyyy", CultureInfo.InvariantCulture).ToUpper();

            var results = new List<AccountDetailsDormantClosed>();
            var checkpoints = new List<IngestionCheckpoint>();

            await using var conn = new OracleConnection(_oracleConnectionString);
            await conn.OpenAsync(ct);

            await using var cmd = conn.CreateCommand();
            cmd.CommandText = "midwareusr.iftas_inact";
            cmd.CommandType = CommandType.StoredProcedure;

            // Single input parameter
            cmd.Parameters.Add("chk_date", OracleDbType.Varchar2, checkDateString, ParameterDirection.Input);

            // Output REF CURSOR
            cmd.Parameters.Add("inact_casa", OracleDbType.RefCursor, ParameterDirection.Output);

            await cmd.ExecuteNonQueryAsync(ct);

            using var reader = ((OracleRefCursor)cmd.Parameters["inact_casa"].Value).GetDataReader();

            var existingColumns = new HashSet<string>(
                Enumerable.Range(0, reader.FieldCount)
                          .Select(i => reader.GetName(i).ToUpperInvariant())
            );

            while (await reader.ReadAsync(ct))
            {
                var accountNumber = existingColumns.Contains("ACCOUNT_NUMBER")
                    ? reader["ACCOUNT_NUMBER"]?.ToString() ?? string.Empty
                    : string.Empty;

                if (string.IsNullOrWhiteSpace(accountNumber))
                    continue;

                var type = existingColumns.Contains("TYPE") && reader["TYPE"] != DBNull.Value
                    ? reader["TYPE"].ToString()!
                    : string.Empty;

                var actionDate = existingColumns.Contains("ACTION_DATE") && reader["ACTION_DATE"] != DBNull.Value
                    ? Convert.ToDateTime(reader["ACTION_DATE"])
                    : DateTime.MinValue;

                // Idempotency check
                /*var alreadyProcessed = await _dbs.IngestionCheckpoints.AnyAsync(
                    x => x.Source == "ACCOUNT_DORMANT_CLOSED_REPORT"
                      && x.AccountNumber == accountNumber,
                    // optionally: && x.Reference == type && x.ActionDate == actionDate
                    ct);

                if (alreadyProcessed)
                    continue;*/

                var report = new AccountDetailsDormantClosed
                {
                    Id = Guid.NewGuid(),
                    Type = type,
                    AccountNumber = accountNumber,
                    ActionDate = actionDate,
                    CreatedAt = DateTime.UtcNow
                };

                results.Add(report);

                checkpoints.Add(new IngestionCheckpoint
                {
                    Source = "ACCOUNT_DORMANT_CLOSED_REPORT",
                    TransactionId = null,
                    AccountNumber = accountNumber,
                    // optionally: Reference = type, ActionDate = actionDate
                    CreatedAt = DateTime.UtcNow
                });
            }

            if (results.Any())
            {
                await _db.AccountDetailsDormantClosed.AddRangeAsync(results, ct);
                // optionally: await _dbs.IngestionCheckpoints.AddRangeAsync(checkpoints, ct);
                await _db.SaveChangesAsync(ct);
            }
        }



        // Extension method to safely get column index
        /*public static class OracleDataReaderExtensions
        {
            public static int GetOrdinalOrDefault(this Oracle.ManagedDataAccess.Client.OracleDataReader reader, string columnName)
            {
                try
                {
                    return reader.GetOrdinal(columnName);
                }
                catch (IndexOutOfRangeException)
                {
                    // Column doesn't exist
                    return -1;
                }
            }
        }*/




        #endregion

        /*#region Active Accounts Report

        private async Task IngestActiveAccountsAsync(DateTime start, DateTime end, CancellationToken ct)
        {
            var activeAccounts = await _bankApi.FetchAsync<AccountDetailsActive>(
                "https://demobank.demo/api/active-accounts", start, end);

            if (!activeAccounts.Any())
                return;

            foreach (var acct in activeAccounts)
            {
                acct.CreatedAt = DateTime.UtcNow;
            }

            await _db.AccountDetailsActive.AddRangeAsync(activeAccounts, ct);
            await _db.SaveChangesAsync(ct);
        }

        #endregion

        #region Dormant / Closed Accounts Report

        private async Task IngestDormantClosedAccountsAsync(DateTime start, DateTime end, CancellationToken ct)
        {
            var dormantClosedAccounts = await _bankApi.FetchAsync<DemoDormantClosedDto>(
                "https://demobank.demo/api/dormant-closed", start, end);

            if (!dormantClosedAccounts.Any())
                return;

            // Map API flags to "Dormant"/"Closed"
            var mapped = dormantClosedAccounts.Select(d => new AccountDetailsDormantClosed
            {
                AccountNumber = d.AccountNumber,
                Type = d.IsDormant ? "Dormant" : d.IsClosed ? "Closed" : "Unknown",
                ActionDate = d.ActionDate,
                CreatedAt = DateTime.UtcNow
            }).ToList();

            await _db.AccountDetailsDormantClosed.AddRangeAsync(mapped, ct);
            await _db.SaveChangesAsync(ct);
        }

        #endregion*/
    }
}
