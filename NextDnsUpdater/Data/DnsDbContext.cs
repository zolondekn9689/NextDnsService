using Microsoft.EntityFrameworkCore;
using NextDnsUpdater.Data.Models;

namespace NextDnsUpdater.Data;

public class DnsDbContext(DbContextOptions<DnsDbContext> options) : DbContext(options)
{
    public DbSet<deny> denylist => Set<deny>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<deny>(entity =>
        {
            entity.ToTable("denylist");
            entity.HasKey(item => item.record_id);
            entity.Property(item => item.id).IsRequired();
            entity.HasIndex(item => item.id).IsUnique();
            entity.HasMany(item => item.schedules).WithOne().HasForeignKey(item => item.deny_id)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<schedule>(entity =>
        {
            entity.ToTable("schedules");
            entity.HasKey(item => new { item.deny_id, item.pause_start, item.pause_end });
        });
    }
}
