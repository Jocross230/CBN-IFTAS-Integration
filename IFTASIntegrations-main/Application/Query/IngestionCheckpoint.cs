namespace IFTASIntegration.Application.Query
{
    public class IngestionCheckpoint
    {
        public string? Source { get; set; }
        public string?   TransactionId { get; set; }
        public string? AccountNumber { get; set; }
        public byte? Month { get; set; }
        public int? Year { get; set; }
        public DateTime CreatedAt { get; set; }
    }

}
