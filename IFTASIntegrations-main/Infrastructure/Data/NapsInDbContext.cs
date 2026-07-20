using Microsoft.EntityFrameworkCore;
using IFTASIntegration.Application.Query;

namespace IFTASIntegration.Infrastructure.Data
{

    public class NapsInDbContext : DbContext
    {
        public NapsInDbContext(DbContextOptions<NapsInDbContext> options) : base(options)
        {
        }
        public DbSet<STPRequest> NapsInflow { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<STPRequest>()
                .ToTable("STP_REQUEST", schema: "dbo") // maps to SunTrustNIP_Inflow.dbo.FTSingleCreditResponse
                .HasKey(x => x.Id); // assumes Id is PK

            // Optionally configure property mapping if needed
        }


    }
}
