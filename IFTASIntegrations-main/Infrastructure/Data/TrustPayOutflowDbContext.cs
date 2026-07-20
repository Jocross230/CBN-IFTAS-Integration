using Microsoft.EntityFrameworkCore;
using IFTASIntegration.Application.Query;

namespace IFTASIntegration.Infrastructure.Data
{
    public class TrustPayOutflowDbContext : DbContext
    {
        public TrustPayOutflowDbContext(DbContextOptions<TrustPayOutflowDbContext> options) : base(options)
        {
        }
        public DbSet<TrustPayOutflow> FundTransferLogs { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TrustPayOutflow>()
                .ToTable("FundTransferLogs", schema: "dbo")// mapping
                .HasKey(x => x.Id);


        }
    }
}
