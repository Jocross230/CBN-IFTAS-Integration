using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace IFTASIntegration.Application.Query
{
    public class TrustpayInflow
    {
        [Key]
        public int? Id { get; set; }

        public string? TransactionType { get; set; }

        public string? CustomerType { get; set; }

        public string? CustomerId { get; set; }

        public string? UserName { get; set; }

        public string? PaymentReference { get; set; }

        public string? Neid { get; set; }

        public string? BillerReference { get; set; }

        public string? PaymentCode { get; set; }

        public string? CustomerEmail { get; set; }

        public string? CustomerPhoneNo { get; set; }

        public string? RawRequestType { get; set; }

        public string? RawRequest { get; set; }

        public string? RawResponse { get; set; }

        public string? SessionId { get; set; }

        public string? SourceApplication { get; set; }

        public string? OriginatorBankCode { get; set; }

        public string? OriginatorBankName { get; set; }

        public string? CurCode { get; set; }

        public string? OriginatorAccountNumber { get; set; }

        public string? OriginatorAccountName { get; set; }

        public string? OriginatorBvn { get; set; }

        public string? BeneficiaryBankCode { get; set; }

        public string? BeneficiaryBankName { get; set; }

        public string? BeneficiaryAccountNumber { get; set; }

        public string? BeneficiaryAccountName { get; set; }

        public string? BeneficiaryBvn { get; set; }

        public string? BeneficiaryKYC { get; set; }

        public string? ChannelCode { get; set; }

        public string? TransactionLocation { get; set; }

        public string? Narration { get; set; }

        public decimal Amount { get; set; }

        public DateTime? RequestTimeStamp { get; set; }

        public DateTime? TransactionDate { get; set; }

        public DateTime? TransactionTimestamp { get; set; }

        public DateTime? ProcessTimeStamp { get; set; }

        public decimal? VatAmount { get; set; }

        public decimal? WhtAmount { get; set; }

        public decimal? AmountCharges { get; set; }

        public int? TryCount { get; set; }

        public string? ResponseCode { get; set; }

        public string? ResponseDescription { get; set; }

        public string? ValueResponseCode { get; set; }

        public string? ValueResponseDescription { get; set; }

        public string? TsqRequest { get; set; }

        public string? TsqResponse { get; set; }

        public DateTime TsqProcesstime { get; set; }

        public string? TsqResponseCode { get; set; }

        public string? BillersCustomerId { get; set; }

        public string? ChargesStatus { get; set; }

        public string? ChargesStatusDesc { get; set; }

        public bool? PushNotification { get; set; }

        public string? CompanyId { get; set; }

        public string? ProviderId { get; set; }

        public string? EtzReference { get; set; }

        public string? Location { get; set; }

        public string? IpAddress { get; set; }

        public string? Os { get; set; }

        public string? LocationAddress { get; set; }

        public string? DeviceId { get; set; }
    }

}
