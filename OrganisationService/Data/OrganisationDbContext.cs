using Microsoft.EntityFrameworkCore;
using OrganisationService.Data.Entities;

namespace OrganisationService.Data
{
    public class OrganisationDbContext : DbContext
    {

        public OrganisationDbContext(DbContextOptions<OrganisationDbContext> options)
            : base(options) { }

        public DbSet<Organisation> Organisations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<Organisation>()
                .HasKey(o => o.OrganisationNumber);

            modelBuilder.Entity<Organisation>()
                .Property(o => o.Created)
                .HasDefaultValueSql("GETUTCDATE()");

            modelBuilder.Entity<Organisation>()
                .Property(o => o.Updated)
                .HasDefaultValueSql("GETUTCDATE()");

        }

    }
}
