using CsvHelper;
using CsvHelper.Configuration;
using IFTASIntegration.Application.Query;
using IFTASIntegration.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.IO.Compression;
namespace IFTASIntegration.Infrastructure.Service
{


    public class CsvExportService
    {
        private readonly ReportDbContext _db;

        public CsvExportService(ReportDbContext db)
        {
            _db = db;
        }

        public async Task<string> ExportTransactionReportAsync(
    DateTime startDate,
    DateTime endDate,
    string? outputFolder = null,
    bool includePending = false,
    CancellationToken ct = default)
        {
            const int batchSize = 50_000;
            int page = 0;

            outputFolder ??= System.IO.Path.Combine(System.IO.Path.GetTempPath(), "Reports");
            Directory.CreateDirectory(outputFolder);

            var zipPath = System.IO.Path.Combine(
                outputFolder,
                $"TransactionReport_{DateTime.UtcNow:yyyyMMdd_HHmm}.zip");

            await using var zipStream = new FileStream(zipPath, FileMode.Create, FileAccess.Write);
            using var archive = new ZipArchive(zipStream, ZipArchiveMode.Create);

            while (true)
            {
                var query = _db.TransactionReport
                    .AsNoTracking()
                    .Where(x =>
                        x.Status == "CONFIRMED" &&
                        x.TRANSACTION_DATE >= startDate &&
                        x.TRANSACTION_DATE <= endDate)
                    .OrderBy(x => x.TRANSACTION_DATE)
                    .Skip(page * batchSize)
                    .Take(batchSize)
                    .Select(x => new TransactionReportCsv
                    {
                        TransactionId = x.Transaction_ID ?? string.Empty,
                        AccountNumber = x.ACCOUNT_NUMBER ?? string.Empty,
                        TransactionDate = x.TRANSACTION_DATE,
                        TransactionAmount = x.TRANSACTION_AMOUNT,
                        TransactionDescription = x.TRANSACTION_DESCRIPTION ?? string.Empty,
                        TransactionType = x.TRANSACTION_TYPE ?? string.Empty,
                        ConversionRate = x.CONVERSION_RATE,
                        PaymentMode = x.PAYMENT_MODE ?? string.Empty,
                        ThirdPartyName = x.THIRD_PARTY_NAME ?? string.Empty,
                        ThirdPartyAccount = x.THIRD_PARTY_ACCOUNT ?? string.Empty,
                        ThirdPartyBank = x.THIRD_PARTY_BANK ?? "UNKNOWN",
                        ThirdPartyPlatform = x.THIRD_PARTY_PLATFORM ?? string.Empty,
                        ThirdPartyTransactionId = x.THIRD_PARTY_TRANSACTION_ID ?? string.Empty,
                        BankBranchCode = x.BRANCH_SORT_CODE ?? string.Empty,
                        TimeStamp = x.TIME_STAMP,
                        CustomerType = x.CustomerType,
                        Status = x.Status,
                        CreatedAt = x.CreatedAt
                    });

                // Write CSV safely into ZIP
                var written = await AddCsvToZipSafe(archive, $"TransactionReport_{page + 1}.csv", query, ct);

                // Stop if fewer than batchSize rows or nothing written
                if (!written || await query.CountAsync(ct) < batchSize)
                    break;

                page++;
            }

            return zipPath;
        }

        private async Task<bool> AddCsvToZipSafe<T>(
            ZipArchive archive,
            string fileName,
            IQueryable<T> query,
            CancellationToken ct)
        {
            var records = await query.ToListAsync(ct);
            if (!records.Any())
                return false;

            var entry = archive.CreateEntry(fileName);
            await using var entryStream = entry.Open();
            await using var writer = new StreamWriter(entryStream);
            using var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                ShouldQuote = args => true,
                HasHeaderRecord = true
            });

            await csv.WriteRecordsAsync(records, ct);
            await writer.FlushAsync();

            return true;
        }



    }
}


