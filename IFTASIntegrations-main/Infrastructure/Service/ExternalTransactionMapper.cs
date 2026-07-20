using IFTASIntegration.Application.Command;

namespace IFTASIntegration.Infrastructure.Service
{
    public static class ExternalTransactionMapper
    {
        public static TransactionReport ToTransactionReport(
            ExternalBankTransactionDto raw)
        {
            return new TransactionReport
            {
                Id = Guid.NewGuid(),

                Transaction_ID = raw.TransactionId,
                ACCOUNT_NUMBER = raw.AccountNumber,
                TRANSACTION_DATE = raw.TransactionDate,
                TRANSACTION_AMOUNT = raw.TransactionAmount,
                TRANSACTION_DESCRIPTION = raw.TransactionDescription,

                TRANSACTION_TYPE = null,     // determined later
                CONVERSION_RATE = 1,
                PAYMENT_MODE = raw.Channel,

                THIRD_PARTY_NAME = null,
                THIRD_PARTY_ACCOUNT = null,
                THIRD_PARTY_BANK = null,
                THIRD_PARTY_PLATFORM = raw.Channel,
                THIRD_PARTY_TRANSACTION_ID = raw.TransactionId,

                BRANCH_SORT_CODE = null,
                TIME_STAMP = DateTime.UtcNow,

                Channel = raw.Channel,
                Status = "PENDING",
                CreatedAt = DateTime.UtcNow
            };
        }
    }

}
