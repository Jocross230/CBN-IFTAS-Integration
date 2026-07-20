using IFTASIntegration.Application.Command;

namespace IFTASIntegration.Infrastructure.Service
{
    public static class PendingTransactionMapper
    {
        public static TransactionReport ToPending(
            ExternalBankTransactionDto dto,
            string channel)
        {
            return new TransactionReport
            {
                Id = Guid.NewGuid(),
                Transaction_ID = dto.TransactionId,
                ACCOUNT_NUMBER = dto.AccountNumber,
                TRANSACTION_DATE = dto.TransactionDate,
                TRANSACTION_AMOUNT = dto.TransactionAmount,
                TRANSACTION_DESCRIPTION = dto.TransactionDescription,

                Channel = channel,
                Status = "PENDING",
                CreatedAt = DateTime.UtcNow
            };
        }
    }

}
