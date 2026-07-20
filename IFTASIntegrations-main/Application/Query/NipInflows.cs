using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IFTASIntegration.Application.Query
{
    public class NipInflows
    {
        [Key]
        public int? Id { get; set; }

        public string? SessionIDField { get; set; }

        public string? NameEnquiryRefField { get; set; }

        public string? DestinationInstitutionCodeField { get; set; }

        public string? ChannelCodeField { get; set; }

        public string? BeneficiaryAccountNameField { get; set; }

        public string? BeneficiaryAccountNumberField { get; set; }

        public string? BeneficiaryBankVerificationNumberField { get; set; }

        public string? BeneficiaryKYCLevelField { get; set; }

        public string? OriginatorAccountNameField { get; set; }

        public string? OriginatorAccountNumberField { get; set; }

        public string? OriginatorBankVerificationNumberField { get; set; }

        public string? OriginatorKYCLevelField { get; set; }

        public string? TransactionLocationField { get; set; }

        public string? NarrationField { get; set; }

        public string? PaymentReferenceField { get; set; }

        public decimal AmountField { get; set; }

        public string? ResponseCodeField { get; set; }

        public string? Status { get; set; }

        public string? BanksResponse { get; set; }

        public DateTime? CaptureDate { get; set; }

        public int? TQueryTryCount { get; set; }

        public DateTime? NextQueryTime { get; set; }

        public string? CollectionsAccount { get; set; }

        public string? PushNotification { get; set; }

        public string? Response_Xml { get; set; }
    }

}
