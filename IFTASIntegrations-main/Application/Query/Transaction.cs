namespace IFTASIntegration.Application.Query;

public class Transaction
{
    public string? PaymentReference { get; set; }
    public DateTime? TransactionDate { get; set; }
    public decimal Amount { get; set; }
    public string? Channel { get; set; }
    public string? Narration { get; set; }
    public string? BeneficiaryBankName { get; internal set; }
    public string? ToAccount { get; internal set; }
    public string? FromAccount { get; internal set; }
    public string? SenderAccountName { get; internal set; }
    public string? BeneficiaryAccountName { get; internal set; }

}
