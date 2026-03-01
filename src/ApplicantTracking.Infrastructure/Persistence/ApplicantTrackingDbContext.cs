using ApplicantTracking.Domain.Entities;
using ApplicantTracking.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace ApplicantTracking.Infrastructure.Persistence;

public sealed class ApplicantTrackingDbContext : DbContext, IUnitOfWork
{
    public DbSet<Candidate> Candidates => Set<Candidate>();
    public DbSet<Timeline> Timelines => Set<Timeline>();

    public ApplicantTrackingDbContext(DbContextOptions<ApplicantTrackingDbContext> options)
        : base(options)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ConfigureCandidate(modelBuilder);
        ConfigureTimeline(modelBuilder);
    }

    private static void ConfigureCandidate(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Candidate>();

        entity.ToTable("candidates");

        entity.HasKey(x => x.IdCandidate);

        entity.Property(x => x.IdCandidate)
            .ValueGeneratedOnAdd();

        entity.Property(x => x.Name)
            .IsRequired()
            .HasMaxLength(80);

        entity.Property(x => x.Surname)
            .IsRequired()
            .HasMaxLength(150);

        entity.Property(x => x.Email)
            .IsRequired()
            .HasMaxLength(250);

        entity.Property(x => x.Birthdate)
            .IsRequired();

        entity.Property(x => x.CreatedAt)
            .IsRequired();

        entity.Property(x => x.LastUpdatedAt);
    }

    private static void ConfigureTimeline(ModelBuilder modelBuilder)
    {
        var entity = modelBuilder.Entity<Timeline>();

        entity.ToTable("timelines");

        entity.HasKey(x => x.IdTimeline);

        entity.Property(x => x.IdTimeline)
            .ValueGeneratedOnAdd();

        entity.Property(x => x.IdTimelineType)
            .IsRequired();

        entity.Property(x => x.IdAggregateRoot)
            .IsRequired();

        entity.Property(x => x.OldData)
            .HasColumnType("varchar(max)");

        entity.Property(x => x.NewData)
            .HasColumnType("varchar(max)");

        entity.Property(x => x.CreatedAt)
            .IsRequired();
    }
}

