using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IFTASIntegration.Application.Query
{
    public class SITOutFlow
    {
        [Key]
        public int? Id { get; set; }

        public string? BankCode { get; set; }

        public string? ToAccount { get; set; }

        public string? BeneficiaryName { get; set; }

        public decimal Amount { get; set; }

        public string? Narration { get; set; }

        public string? TransactionReference { get; set; }

        public string? TransferType { get; set; }

        public string? FromAccount { get; set; }

        public string? FromAccountName { get; set; }

        public string? AliasFromAccount { get; set; }

        public string? NEBeneficiaryAccountName { get; set; }

        public string? PostingReference { get; set; }

        public string? CapturedBy { get; set; }

        public DateTime? CaptureDate { get; set; }

        public string? Status { get; set; }

        public string? BatchId { get; set; }

        public DateTime? TransactionDate { get; set; }

        public string? ResponseCode { get; set; }

        public string? ResponseDescription { get; set; }

        public string? Branch { get; set; }

        public string? ApprovedBy { get; set; }

        public DateTime? ApprovalDate { get; set; }

        public string? ApprovalComment { get; set; }

        public string? BeneficiaryBankName { get; set; }

        public bool? SingleDebit { get; set; }

        public string? SessionId { get; set; }

        public string? NameEnquiryRef { get; set; }

        public string? Charges_Status { get; set; }
    }

}
