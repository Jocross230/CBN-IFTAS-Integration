namespace IFTASIntegration.Application.Command
{
    public class AccountDetailsDormantClosed
    {
        public Guid Id { get; set; }
        public string Type { get; set; } = null!; // Dormant / Closed
        public string AccountNumber { get; set; } = null!;
        public DateTime ActionDate { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
