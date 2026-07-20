using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IFTASIntegration.Application.Query
{
    public class TrustPayOutflow
    {
        [Key]
        public int? Id { get; set; }

        public string? PaymentReference { get; set; }

        public string? SessionId { get; set; }

        public string? FromAccount { get; set; }

        public string? ToAccount { get; set; }

        public decimal Amount { get; set; }

        public string? TransferType { get; set; }

        public string? DestInstitutionCode { get; set; }

        public string? Remarks { get; set; }

        public DateTime? TransactionDate { get; set; }

        public string? Status { get; set; }

        public string? ResponseCode { get; set; }

        public string? ResponseDescription { get; set; }

        public string? StbStatusCode { get; set; }

        public string? StbStatusMessage { get; set; }

        public string? SenderAccountName { get; set; }

        public string? BeneficiaryAccountName { get; set; }
    }

}
