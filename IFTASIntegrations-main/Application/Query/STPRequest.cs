using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace IFTASIntegration.Application.Query
{
    public class STPRequest
    {
        [Key]
        public int? Id { get; set; }

        [Required]
        [StringLength(50)]
        public string? BankCode { get; set; }

        [Required]
        public int? PartitionId { get; set; }

        public DateTime? CompletedDate { get; set; }

        public DateTime? DownloadCompletedDate { get; set; }

        public string? Hp { get; set; }

        public DateTime? InitiatedDate { get; set; }

        public DateTime? PostCompletedDate { get; set; }

        public int? ProcessedCount { get; set; }

        public bool? ReinitializingFromRestart { get; set; }

        
        public string? RequestId { get; set; }

        
        public string? RequestType { get; set; }

        
        public string? ResponseCode { get; set; }

        
        public string? ResponseMessage { get; set; }

        public int? RetryCount { get; set; }

        
        public string? SessionNo { get; set; }

        
        public string? Status { get; set; }

        public decimal TotalAmt { get; set; }

        public int? TotalCount { get; set; }

        public DateTime? UploadCompletedDate { get; set; }
    }
}
