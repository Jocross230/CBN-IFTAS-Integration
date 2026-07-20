using System.ComponentModel.DataAnnotations;

namespace IFTASIntegration.Application.Query
{
    public class BankList
    {
        [Key]
        public string? institutionCode { get; set; }
        public string? InstitutionName { get; set; }
    }
}
