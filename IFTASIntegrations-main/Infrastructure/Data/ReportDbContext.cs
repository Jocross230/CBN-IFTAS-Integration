using IFTASIntegration.Application.Command;
using IFTASIntegration.Application.Query;
using Microsoft.EntityFrameworkCore;

namespace IFTASIntegration.Infrastructure.Data
{
    public class ReportDbContext : DbContext
    {
        public ReportDbContext(DbContextOptions<ReportDbContext> options)
            : base(options) { }

        public DbSet<TransactionReport> TransactionReport { get; set; }
        public DbSet<IngestionCheckpoint> IngestionCheckpoints { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<TransactionReport>()
                .HasIndex(x => new { x.Channel, x.Transaction_ID })
                .IsUnique();
            modelBuilder.Entity<IngestionCheckpoint>()
    .HasKey(x => new { x.Source, x.TransactionId });
        }
        

        

    }


}
