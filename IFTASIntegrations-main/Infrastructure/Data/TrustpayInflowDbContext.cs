using Microsoft.EntityFrameworkCore;
using IFTASIntegration.Application.Query;

namespace IFTASIntegration.Infrastructure.Data;

public class TrustpayInflowDbContext : DbContext
{
    public TrustpayInflowDbContext(DbContextOptions<TrustpayInflowDbContext> options) : base(options)
    {
    }
    public DbSet<TrustpayInflow> VirtualTransectionLogs { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TrustpayInflow>()
            .ToTable("FTSingleCreditResponse", schema: "dbo") 
            .HasKey(x => x.Id); 

        
    }
}

