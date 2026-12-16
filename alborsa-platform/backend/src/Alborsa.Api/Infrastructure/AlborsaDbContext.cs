using Alborsa.MarketData;
using Microsoft.EntityFrameworkCore;

namespace Alborsa.Api.Infrastructure;

public sealed class AlborsaDbContext(DbContextOptions<AlborsaDbContext> options) : DbContext(options)
{
    public DbSet<Instrument> Instruments => Set<Instrument>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.HasDefaultSchema("market_data");
        modelBuilder.Entity<Instrument>(entity =>
        {
            entity.HasKey(x => x.Id);
            entity.Property(x => x.Symbol).HasMaxLength(32).IsRequired();
            entity.HasIndex(x => x.Symbol).IsUnique();
            entity.Property(x => x.NameAr).HasMaxLength(160).IsRequired();
            entity.Property(x => x.Category).HasMaxLength(64).IsRequired();
            entity.Property(x => x.Unit).HasMaxLength(64);
            entity.Property(x => x.LastPrice).HasPrecision(19, 6);
            entity.Property(x => x.ChangePercent).HasPrecision(9, 4);
        });
    }
}
