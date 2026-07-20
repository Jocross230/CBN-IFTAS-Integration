using Microsoft.EntityFrameworkCore;
using IFTASIntegration.Application.Query;

namespace IFTASIntegration.Infrastructure.Data
{

    public class NipOutflowDbContext : DbContext
    {
        public NipOutflowDbContext(DbContextOptions<NipOutflowDbContext> options) : base(options)
        {
        }
        public DbSet<Stb_Stb> transections { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Stb_Stb>()
                .ToTable("transactions", schema: "dbo")
                .HasKey(x => x.Id);


        }
    }
}
