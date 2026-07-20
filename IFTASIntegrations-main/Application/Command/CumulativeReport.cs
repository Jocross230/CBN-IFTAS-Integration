namespace IFTASIntegration.Application.Command
{
    public class CumulativeReport
    {
        public Guid Id { get; set; }
        public string AccountNumber { get; set; } = null!;
        public decimal DebitSum { get; set; }
        public decimal CreditSum { get; set; }
        public byte Month { get; set; }
        public int Year { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
