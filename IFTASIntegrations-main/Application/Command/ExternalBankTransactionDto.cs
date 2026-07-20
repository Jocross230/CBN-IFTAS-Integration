namespace IFTASIntegration.Application.Command
{
    public class ExternalBankTransactionDto
    {
        public string? TransactionId { get; set; }
        public string? AccountNumber { get; set; }
        public DateTime TransactionDate { get; set; }
        public decimal TransactionAmount { get; set; }
        public string? TransactionDescription { get; set; }

        public string? TransactionType { get; set; } // Debit / Credit
        public decimal? ConversionRate { get; set; }
        public string? PaymentMode { get; set; }

        public string? ThirdPartyName { get; set; }
        public string? ThirdPartyAccount { get; set; }
        public string? ThirdPartyBank { get; set; }
        public string? ThirdPartyPlatform { get; set; }
        public string? ThirdPartyTransactionId { get; set; }

        public string? BankBranchCode { get; set; }
        public DateTime TimeStamp { get; set; }

        public string? CustomerType { get; set; } // Individual | Corporate
        public string? Channel { get; set; }

        public string? Status { get; set; } // Pending | Confirmed
        public DateTime CreatedAt { get; set; }
    }

}
