using Microsoft.EntityFrameworkCore;
using IFTASIntegration.Application.Query;

namespace IFTASIntegration.Infrastructure.Data;

public class RetailOutflowDbContext : DbContext
{
    public RetailOutflowDbContext(DbContextOptions<RetailOutflowDbContext> options) : base(options) { }

    public DbSet<Transactions> Transact { get; set; }

    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Transactions>()
            .ToTable("Transactions", schema: "dbo") // maps to SunTrustNIP_Inflow.dbo.FTSingleCreditResponse
            .HasKey(x => x.Id); // assumes Id is PK

        // Optionally configure property mapping if needed
    }
}

