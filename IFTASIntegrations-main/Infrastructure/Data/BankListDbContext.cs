using Microsoft.EntityFrameworkCore;
using IFTASIntegration.Application.Query;


namespace IFTASIntegration.Infrastructure.Data 
{ 

    public class BankListDbContext : DbContext
    {
        public BankListDbContext(DbContextOptions<BankListDbContext> options) : base(options)
        {
        }
        public DbSet<BankList> BankLists { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BankList>()
                .ToTable("NipInstitution", schema: "dbo")
                .HasKey(x => x.institutionCode); // assumes Id is PK
            
            //base.OnModelCreating(modelBuilder);
            // Optionally configure property mapping if needed
        }
    }
}

