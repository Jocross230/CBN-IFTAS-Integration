using System.ComponentModel.DataAnnotations;

namespace IFTASIntegration.Application.Query
{
    public class Transactions
    {
        [Key]
        public string? Id { get; set; }
        public string? TransactionType { get; set; }
        public string? CustomerType { get; set; }
        public string? CustomerId { get; set; }
        public string? UserName { get; set; }
        public string? PaymentReference { get; set; }
        public string? NEID { get; set; }
        public string? BillerReference { get; set; }
        public string? PaymentCode { get; set; }
        public string? CustomerEmail { get; set; }
        public string? CustomerPhoneNo { get; set; }
        public string? RawRequestType { get; set; }
        public string? RawRequest { get; set; }
        public string? RawResponse { get; set; }
        public string? SessionID { get; set; }
        public string? SourceApplication { get; set; }
        public string? OriginatorBankCode { get; set; }
        public string? OriginatorBankName { get; set; }
        public string? Cur_Code { get; set; }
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
        public DateTime? ProcesseTimeStamp { get; set; }
        public decimal? VATAmount { get; set; }
        public decimal? WHTAmount { get; set; }
        public decimal? AmountCharges { get; set; }
        public int? TryCount { get; set; }
        public string? ResponseCode { get; set; }
        public string? ResponseDescription { get; set; }
        public string? ValueResponseCode { get; set; }
        public string? ValueResponseDescription { get; set; }
        public string? Tsq_Request { get; set; }
        public string? Tsq_Response { get; set; }
        public DateTime? Tsq_ProcessTime { get; set; }
        public string? Tsq_ResponseCode { get; set; }
        public string? BillersCustomerId { get; set; }
        public int? Charges_Status { get; set; }
        public string? Charges_Status_Desc { get; set; }
        public string? PushNotification { get; set; }
        public string? CompanyId { get; set; }
        public string? ProviderId { get; set; }
        public string? EtzReference { get; set; }
        public string? Location { get; set; }
        public string? IpAddress { get; set; }
        public string? Os { get; set; }
        public string? Location_Address { get; set; }
        public string? DeviceId { get; set; }
    }
}
