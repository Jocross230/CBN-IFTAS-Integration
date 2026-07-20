using Microsoft.EntityFrameworkCore;
using IFTASIntegration.Application.Query;

namespace IFTASIntegration.Infrastructure.Data
{
    public class SITDbContext : DbContext
    {
        public SITDbContext(DbContextOptions<SITDbContext> options) : base(options) 
        {
        }
        public DbSet<SITOutFlow> TransferDetail { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SITOutFlow>()
                .ToTable("TransferDetails", schema: "dbo") // maps to SunTrustNIP_Inflow.dbo.FTSingleCreditResponse
                .HasKey(x => x.Id); // assumes Id is PK

            // Optionally configure property mapping if needed
        }
    }
}
