using DuAnTest.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace DuAnTest.Infrastructure;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    // Đây là dòng quan trọng nhất:
    public DbSet<Holiday> Holidays { get; set; } 

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Thiết lập UNIQUE cho cặp (HolidayName và Date) như yêu cầu của bạn
        modelBuilder.Entity<Holiday>()
            .HasIndex(h => new { h.HolidayName, h.Date })
            .IsUnique();

        base.OnModelCreating(modelBuilder);
    }
}