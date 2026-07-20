using IFTASIntegration.Application.Command;
namespace IFTASIntegration.Infrastructure.Data
{
    using Microsoft.EntityFrameworkCore;

    namespace IFTASIntegration.Infrastructure.Data
    {
        public class ReportingDbContext : DbContext
        {
            public ReportingDbContext(DbContextOptions<ReportingDbContext> options)
                : base(options)
            {
            }

            public DbSet<CumulativeReport> CumulativeReport { get; set; }
            public DbSet<AccountDetailsActive> AccountDetailsActive { get; set; }
            public DbSet<AccountDetailsDormantClosed> AccountDetailsDormantClosed { get; set; }

            protected override void OnModelCreating(ModelBuilder modelBuilder)
            {
                base.OnModelCreating(modelBuilder);

                modelBuilder.Entity<CumulativeReport>()
                    .HasKey(x => x.Id);
                modelBuilder.Entity<CumulativeReport>()
                    .HasIndex(x => new { x.Year, x.Month });

                modelBuilder.Entity<AccountDetailsActive>()
                    .HasKey(x => x.Id);
                modelBuilder.Entity<AccountDetailsActive>()
                    .HasIndex(x => x.AccountNumber)
                    .IsUnique();

                modelBuilder.Entity<AccountDetailsDormantClosed>()
                    .HasKey(x => x.Id);
                modelBuilder.Entity<AccountDetailsDormantClosed>()
                    .HasIndex(x => new { x.Type, x.ActionDate });
            }
        }

        
    }

}
