using ApplicantTracking.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace ApplicantTracking.Infrastructure.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) :
            base(options) { }

        public DbSet<Candidate> Candidates { get; set; }
        public DbSet<Timeline> Timelines { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Candidate>().HasKey(c => c.IdCandidate);
            modelBuilder.Entity<Timeline>().HasKey(t => t.EventId);
        }
    }
}
