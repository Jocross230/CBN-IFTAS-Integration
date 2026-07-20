using Microsoft.EntityFrameworkCore;
using IFTASIntegration.Application.Query;

namespace IFTASIntegration.Infrastructure.Data 
{ 
    public class NipInflowsDbContext : DbContext
    {
        public NipInflowsDbContext(DbContextOptions<NipInflowsDbContext> options) : base(options)
        {
        }
        public DbSet<NipInflows> FTSingleCreditResponse { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<NipInflows>()
                .ToTable("FTSingleCreditResponse", schema: "dbo") // maps to SunTrustNIP_Inflow.dbo.FTSingleCreditResponse
                .HasKey(x => x.Id); // assumes Id is PK

            // Optionally configure property mapping if needed
        }
    }
}

