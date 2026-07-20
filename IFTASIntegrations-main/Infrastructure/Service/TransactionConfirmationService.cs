using IFTASIntegration.Application.Command;
using IFTASIntegration.Application.Query;
using IFTASIntegration.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;
using System.Linq.Expressions;
//using System.Text.RegularExpressions;

namespace IFTASIntegration.Infrastructure.Service
{
    public class TransactionConfirmationService
    {
        private readonly ReportDbContext _reportDb;
        private readonly NapsInDbContext _nap;
        private readonly RetailOutflowDbContext _retail;
        private readonly BankListDbContext _banklist;
        private readonly NipInflowsDbContext _nipIn;
        private readonly NipOutflowDbContext _nipOut;
        private readonly TrustpayInflowDbContext _tpIn;
        private readonly TrustPayOutflowDbContext _tpOut;
        private readonly SITDbContext _sit;
        private readonly ILogger<TransactionConfirmationService> _logger;

        public TransactionConfirmationService(ILogger<TransactionConfirmationService> logger,
            ReportDbContext reportDb,
            NapsInDbContext nap,
            RetailOutflowDbContext retail,
            BankListDbContext banklist,
            NipInflowsDbContext nipIn,
            NipOutflowDbContext nipOut,
            TrustpayInflowDbContext tpIn,
            TrustPayOutflowDbContext tpOut,
            SITDbContext sit)
        {
            _logger = logger;
            _reportDb = reportDb;
            _nap = nap;
            _retail = retail;
            _banklist = banklist;
            _nipIn = nipIn;
            _nipOut = nipOut;
            _tpIn = tpIn;
            _tpOut = tpOut;
            _sit = sit;
        }
        public async Task ConfirmAsync(DateTime start,
    DateTime end, CancellationToken ct = default)
        {
            
            var pending = await _reportDb.TransactionReport
                .Where(x => x.Status == "PENDING"
                            && !string.IsNullOrEmpty(x.THIRD_PARTY_PLATFORM)
                            && x.THIRD_PARTY_PLATFORM != "INTERNAL")
                .OrderBy(x => x.CreatedAt)
                .Take(50)
                .ToListAsync(ct);

            if (!pending.Any())
                return;

            // 2️⃣ Bank dictionary (optional)
            var bankDictionary = await _banklist.BankLists
                .AsNoTracking()
                .Where(b => !string.IsNullOrWhiteSpace(b.institutionCode))
                .GroupBy(b => b.institutionCode!.Trim())
                .ToDictionaryAsync(g => g.Key, g => g.First().InstitutionName, ct);

            // 3️⃣ Load relevant channel transactions
            DateTime fromDate = DateTime.UtcNow.AddDays(-1); // last 24h

            var nipInflows = await _nipIn.FTSingleCreditResponse
                .Where(x => x.CaptureDate >= fromDate)
                .AsNoTracking()
                .ToListAsync(ct);

            var nipOutflows = await _nipOut.transections
                .Where(x => x.TransactionDate >= fromDate)
                .AsNoTracking()
                .ToListAsync(ct);

            var tpInflows = await _tpIn.VirtualTransectionLogs
                .Where(x => x.TransactionDate >= fromDate)
                .AsNoTracking()
                .ToListAsync(ct);

            var tpOutflows = await _tpOut.FundTransferLogs
                .Where(x => x.TransactionDate >= fromDate)
                .AsNoTracking()
                .ToListAsync(ct);

            var sits = await _sit.TransferDetail
                .Where(x => x.TransactionDate >= fromDate)
                .AsNoTracking()
                .ToListAsync(ct);

            var retails = await _retail.Transact
                .Where(x => x.TransactionDate >= fromDate)
                .AsNoTracking()
                .ToListAsync(ct);

            // 4️⃣ Build lookup dictionaries
            var nipInDict = nipInflows.Where(x => !string.IsNullOrEmpty(x.SessionIDField))
                .ToDictionary(x => x.SessionIDField!, x => x);

            var nipOutDict = nipOutflows.Where(x => !string.IsNullOrEmpty(x.SessionID))
                .ToDictionary(x => x.SessionID!, x => x);

            var tpInDict = tpInflows.Where(x => !string.IsNullOrEmpty(x.SessionId))
                .ToDictionary(x => x.SessionId!, x => x);

            var tpOutDict = tpOutflows.Where(x => !string.IsNullOrEmpty(x.SessionId))
                .ToDictionary(x => x.SessionId!, x => x);

            var sitDict = sits.Where(x => !string.IsNullOrEmpty(x.SessionId))
                .ToDictionary(x => x.SessionId!, x => x);

            var retailDict = retails.Where(x => !string.IsNullOrEmpty(x.SessionID))
                .ToDictionary(x => x.SessionID!, x => x);

            // 5️⃣ Confirm transactions by THIRD_PARTY_PLATFORM
            foreach (var tx in pending)
            {
                var platform = tx.THIRD_PARTY_PLATFORM;
                var sessionId = ExtractSessionId(tx.TRANSACTION_DESCRIPTION ?? string.Empty);

                if (string.IsNullOrEmpty(sessionId))
                    continue; // cannot match

                switch (platform)
                {
                    case "NIP":
                    case "Others":

                        if (nipInDict.TryGetValue(sessionId, out var nipIn))
                        {
                            tx.TRANSACTION_TYPE = "CREDIT";
                            tx.THIRD_PARTY_NAME = nipIn.OriginatorAccountNameField;
                            tx.THIRD_PARTY_ACCOUNT = nipIn.OriginatorAccountNumberField;
                            tx.THIRD_PARTY_TRANSACTION_ID = nipIn.SessionIDField;
                            tx.Channel = "NIP-INFLOW";
                            tx.Status = "CONFIRMED";
                        }
                        else if (nipOutDict.TryGetValue(sessionId, out var nipOut))
                        {
                            tx.TRANSACTION_TYPE = "DEBIT";
                            tx.THIRD_PARTY_NAME = nipOut.BeneficiaryAccountName;
                            tx.THIRD_PARTY_ACCOUNT = nipOut.BeneficiaryAccountNumber;
                            tx.THIRD_PARTY_TRANSACTION_ID = nipOut.SessionID;
                            tx.Channel = "NIP-OUTFLOW";
                            tx.Status = "CONFIRMED";
                        }
                        break;

                    case "CIP":
                    case "NEFT":
                    case "RTGS":

                        if (retailDict.TryGetValue(sessionId, out var retail))
                        {
                            tx.TRANSACTION_TYPE = retail.TransactionType?.ToUpper();
                            tx.THIRD_PARTY_NAME = retail.OriginatorAccountName;
                            tx.THIRD_PARTY_ACCOUNT = retail.OriginatorAccountNumber;
                            tx.THIRD_PARTY_BANK = retail.OriginatorBankName;
                            tx.THIRD_PARTY_TRANSACTION_ID = retail.SessionID;
                            tx.PAYMENT_MODE = retail.ChannelCode;
                            tx.Channel = platform;
                            tx.Status = "CONFIRMED";
                        }
                        break;

                    case "TRUSTPAY-INFLOW":

                        if (tpInDict.TryGetValue(sessionId, out var tpIn))
                        {
                            tx.TRANSACTION_TYPE = "CREDIT";
                            tx.THIRD_PARTY_NAME = tpIn.OriginatorAccountName;
                            tx.THIRD_PARTY_ACCOUNT = tpIn.OriginatorAccountNumber;
                            tx.THIRD_PARTY_TRANSACTION_ID = tpIn.SessionId;
                            tx.Channel = "TRUSTPAY-INFLOW";
                            tx.Status = "CONFIRMED";
                        }
                        break;

                    case "TRUSTPAY-OUTFLOW":

                        if (tpOutDict.TryGetValue(sessionId, out var tpOut))
                        {
                            tx.TRANSACTION_TYPE = "DEBIT";
                            tx.THIRD_PARTY_NAME = tpOut.BeneficiaryAccountName;
                            tx.THIRD_PARTY_ACCOUNT = tpOut.ToAccount;
                            tx.THIRD_PARTY_TRANSACTION_ID = tpOut.SessionId;
                            tx.Channel = "TRUSTPAY-OUTFLOW";
                            tx.Status = "CONFIRMED";
                        }
                        break;

                    case "SIT":

                        if (sitDict.TryGetValue(sessionId, out var sit))
                        {
                            tx.TRANSACTION_TYPE = sit.TransferType?.ToUpper();
                            tx.THIRD_PARTY_NAME = sit.FromAccountName;
                            tx.THIRD_PARTY_ACCOUNT = sit.FromAccount;
                            tx.THIRD_PARTY_TRANSACTION_ID = sit.SessionId;
                            tx.Channel = "SIT";
                            tx.Status = "CONFIRMED";
                        }
                        break;
                }
            }


            // 6️⃣ Persist all changes
            await _reportDb.SaveChangesAsync(ct);

            _logger.LogInformation("Confirmed transactions: {Count}", pending.Count(x => x.Status == "CONFIRMED"));
        }




        private static string? ExtractSessionId(string description)
        {
            if (string.IsNullOrEmpty(description))
                return null;

            var match = Regex.Match(description, @"0000\d{15,25}");
            return match.Success ? match.Value : null;
        }




    }
}
