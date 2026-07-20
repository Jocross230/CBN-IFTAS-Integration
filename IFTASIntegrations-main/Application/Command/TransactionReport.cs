using System.Text.Json.Serialization;

namespace IFTASIntegration.Application.Command
{
    // using System;

    public class TransactionReport
    {
        public Guid Id { get; set; }

        public string? Transaction_ID { get; set; }

        public string? ACCOUNT_NUMBER { get; set; }
        public DateTime TRANSACTION_DATE { get; set; }
        public decimal TRANSACTION_AMOUNT { get; set; }
        public string? TRANSACTION_DESCRIPTION { get; set; }

        public string? TRANSACTION_TYPE { get; set; } // Debit / Credit
        public decimal CONVERSION_RATE { get; set; }
        public string? PAYMENT_MODE { get; set; }

        public string? THIRD_PARTY_NAME { get; set; }
        public string? THIRD_PARTY_ACCOUNT { get; set; }
        public string? THIRD_PARTY_BANK { get; set; }
        public string? THIRD_PARTY_PLATFORM { get; set; }
        public string? THIRD_PARTY_TRANSACTION_ID { get; set; }

        public string? BRANCH_SORT_CODE { get; set; }
        public DateTime TIME_STAMP { get; set; }

        public string? CustomerType { get; set; } // Individual | Corporate
        public string? Channel { get; set; }

        public string? Status { get; set; } // Pending | Confirmed
        public DateTime CreatedAt { get; set; }
    }


}
