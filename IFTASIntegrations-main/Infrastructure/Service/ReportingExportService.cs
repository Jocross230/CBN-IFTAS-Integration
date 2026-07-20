using CsvHelper;
using CsvHelper.Configuration;
using IFTASIntegration.Infrastructure.Data;
using IFTASIntegration.Infrastructure.Data.IFTASIntegration.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.IO.Compression;

namespace IFTASIntegration.Infrastructure.Service
{
    public class ReportingExportService
    {
        private readonly ReportingDbContext _db;

        public ReportingExportService(ReportingDbContext db)
        {
            _db = db;
        }
        public async Task<string> ExportReportsAsync(
    string? outputFolder = null,
    CancellationToken ct = default)
        {
            // 1️⃣ Default folder if none provided
            outputFolder ??= Path.Combine(Path.GetTempPath(), "Reports");
            Directory.CreateDirectory(outputFolder);

            // 2️⃣ Create timestamped ZIP path
            var zipPath = Path.Combine(
                outputFolder,
                $"Reports_{DateTime.UtcNow:yyyyMMdd_HHmm}.zip");

            await using var zipStream = new FileStream(zipPath, FileMode.Create, FileAccess.Write);
            using var archive = new ZipArchive(zipStream, ZipArchiveMode.Create);

            // 3️⃣ Only include records ingested in the last 24 hours
            var since = DateTime.UtcNow.AddHours(-24);

            // 4️⃣ Add each report to a folder in the ZIP
            await AddCsvToZipFolder(
                archive,
                "CumulativeReport",
                "CumulativeReport.csv",
                _db.CumulativeReport.AsNoTracking().Where(x => x.CreatedAt >= since),
                ct);

            await AddCsvToZipFolder(
                archive,
                "AccountDetailsActive",
                "AccountDetailsActive.csv",
                _db.AccountDetailsActive.AsNoTracking().Where(x => x.CreatedAt >= since),
                ct);

            await AddCsvToZipFolder(
                archive,
                "AccountDetailsDormantClosed",
                "AccountDetailsDormantClosed.csv",
                _db.AccountDetailsDormantClosed.AsNoTracking().Where(x => x.CreatedAt >= since),
                ct);

            return zipPath;
        }

        private async Task AddCsvToZipFolder<T>(
            ZipArchive archive,
            string folderName,
            string fileName,
            IQueryable<T> query,
            CancellationToken ct)
        {
            if (archive == null) throw new ArgumentNullException(nameof(archive));
            if (folderName == null) throw new ArgumentNullException(nameof(folderName));
            if (fileName == null) throw new ArgumentNullException(nameof(fileName));
            if (query == null) throw new ArgumentNullException(nameof(query));

            var records = await query.ToListAsync(ct);

            if (!records.Any())
                return; // skip empty report

            // Create folder path inside ZIP
            var entryPath = $"{folderName}/{fileName}";
            var entry = archive.CreateEntry(entryPath);

            await using var entryStream = entry.Open();
            await using var writer = new StreamWriter(entryStream);
            using var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                ShouldQuote = args => true // quote all values
            });

            await csv.WriteRecordsAsync(records, ct);
        }

        /*public async Task<string> ExportReportsAsync(
    string? outputFolder = null,
    CancellationToken ct = default)
        {
            // 1️⃣ Use default temp folder if none provided
            outputFolder ??= System.IO.Path.Combine(System.IO.Path.GetTempPath(), "Reports");
            Directory.CreateDirectory(outputFolder);

            // 2️⃣ Create timestamped ZIP path
            var zipPath = System.IO.Path.Combine(
                outputFolder,
                $"Reports_{DateTime.UtcNow:yyyyMMdd_HHmm}.zip");

            // 3️⃣ Only include records ingested in the last 24 hours
            var since = DateTime.UtcNow.AddHours(-24);

            await using var zipStream = new FileStream(zipPath, FileMode.Create, FileAccess.Write);
            using var archive = new ZipArchive(zipStream, ZipArchiveMode.Create);

            // 4️⃣ Add each report to ZIP
            await AddCsvToZip(
                archive,
                "CumulativeReport.csv",
                _db.CumulativeReport
                    .AsNoTracking()
                    .Where(x => x.CreatedAt >= since),
                ct);

            await AddCsvToZip(
                archive,
                "AccountDetailsActive.csv",
                _db.AccountDetailsActive
                    .AsNoTracking()
                    .Where(x => x.CreatedAt >= since),
                ct);

            await AddCsvToZip(
                archive,
                "AccountDetailsDormantClosed.csv",
                _db.AccountDetailsDormantClosed
                    .AsNoTracking()
                    .Where(x => x.CreatedAt >= since),
                ct);

            return zipPath;
        }

        private async Task AddCsvToZip<T>(
            ZipArchive archive,
            string fileName,
            IQueryable<T> query,
            CancellationToken ct)
        {
            if (archive == null) throw new ArgumentNullException(nameof(archive));
            if (fileName == null) throw new ArgumentNullException(nameof(fileName));
            if (query == null) throw new ArgumentNullException(nameof(query));

            // Materialize query
            var records = await query.ToListAsync(ct);

            if (!records.Any())
                return; // skip empty report

            // Create new entry in ZIP
            var entry = archive.CreateEntry(fileName);

            await using var entryStream = entry.Open();
            await using var writer = new StreamWriter(entryStream);
            using var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture)
            {
                ShouldQuote = args => true // quote all values
            });

            await csv.WriteRecordsAsync(records, ct);
        }*/

    }
}
