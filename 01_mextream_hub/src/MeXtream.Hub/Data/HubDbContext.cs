using Microsoft.EntityFrameworkCore;

namespace MeXtream.Hub.Data;

public sealed class SchemaMigration
{
    public int Id { get; set; }

    public DateTimeOffset AppliedAt { get; set; }
}

public sealed class HubDbContext : DbContext
{
    public HubDbContext(DbContextOptions<HubDbContext> options)
        : base(options)
    {
    }

    public DbSet<SchemaMigration> SchemaMigrations => Set<SchemaMigration>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        ArgumentNullException.ThrowIfNull(modelBuilder);
        modelBuilder.Entity<SchemaMigration>(entity =>
        {
            entity.ToTable("schema_migrations");
            entity.HasKey(item => item.Id);
            entity.Property(item => item.Id)
                .HasColumnName("id")
                .UseIdentityByDefaultColumn();
            entity.Property(item => item.AppliedAt)
                .HasColumnName("aplicada_en")
                .HasColumnType("timestamp with time zone")
                .IsRequired();
        });
    }
}
