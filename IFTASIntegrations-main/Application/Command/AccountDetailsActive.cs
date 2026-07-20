namespace IFTASIntegration.Application.Command
{
    public class AccountDetailsActive
    {
        public Guid Id { get; set; }
        public string AccountName { get; set; } = null!;
        public string AccountNumber { get; set; } = null!;
        public string? Currency { get; set; }
        public string? CustomerType { get; set; }
        public string? AccountType { get; set; }
        public string? CustomerInfo { get; set; }
        public DateTime? AccountOpeningDate { get; set; }
        public string? SortCode { get; set; }
        public string? BVN { get; set; }
        public string? CustomerEmail { get; set; }
        public string? Phone { get; set; }
        public string? Address { get; set; }
        public string? BankBranchCode { get; set; }
        public string? BranchState { get; set; }
        public string? BranchName { get; set; }
        public string? BranchAddress { get; set; }
        public string? CACType { get; set; }
        public string? CACNumber { get; set; }
        public string? TIN { get; set; }
        public string? NIN { get; set; }
        public string? SignatoryClass { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
