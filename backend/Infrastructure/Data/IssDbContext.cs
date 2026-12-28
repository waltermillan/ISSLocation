using Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Data;

public class IssDbContext(DbContextOptions<IssDbContext> options) : DbContext(options)
{
    public DbSet<IssPosition> Positions => Set<IssPosition>();
    public DbSet<SyncError> SyncErrors => Set<SyncError>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<IssPosition>(entity =>
        {
            entity.ToTable("iss_positions");
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Id).HasColumnName("id");
            entity.Property(p => p.Latitude).HasColumnName("latitude");
            entity.Property(p => p.Longitude).HasColumnName("longitude");
            entity.Property(p => p.RecordedAt).HasColumnName("recorded_at");
            entity.HasIndex(p => p.RecordedAt).IsUnique();
        });

        modelBuilder.Entity<SyncError>(entity =>
        {
            entity.ToTable("sync_errors");
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.OccurredAt).HasColumnName("occurred_at");
            entity.Property(e => e.Message).HasColumnName("message").HasMaxLength(SyncError.MaxMessageLength);
            entity.HasIndex(e => e.OccurredAt);
        });
    }
}
