using Microsoft.EntityFrameworkCore;
using zinXApp.Models;

namespace zinXApp.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<AppUser> AppUsers => Set<AppUser>();
    public DbSet<Package> Packages => Set<Package>();
    public DbSet<PriceItem> PriceItems => Set<PriceItem>();
    public DbSet<BirthdayOrder> BirthdayOrders => Set<BirthdayOrder>();
    public DbSet<Payment> Payments => Set<Payment>();
    public DbSet<RemarisInvoice> RemarisInvoices => Set<RemarisInvoice>();
    public DbSet<OrderAnimator> OrderAnimators => Set<OrderAnimator>();
    public DbSet<FoodEntry> FoodEntries => Set<FoodEntry>();
    public DbSet<CakeEntry> CakeEntries => Set<CakeEntry>();
    public DbSet<ExtraCelebrant> ExtraCelebrants => Set<ExtraCelebrant>();
    public DbSet<ExtraAnimator> ExtraAnimators => Set<ExtraAnimator>();
    public DbSet<ExtraOptionEntry> ExtraOptionEntries => Set<ExtraOptionEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BirthdayOrder>()
            .HasOne(o => o.Package)
            .WithMany(p => p.BirthdayOrders)
            .HasForeignKey(o => o.PackageId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<BirthdayOrder>()
            .HasOne(o => o.CreatedByUser)
            .WithMany(u => u.BirthdayOrders)
            .HasForeignKey(o => o.CreatedByUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<BirthdayOrder>()
            .HasOne(o => o.Payment)
            .WithOne(p => p.BirthdayOrder)
            .HasForeignKey<Payment>(p => p.BirthdayOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Payment>()
            .HasMany(p => p.RemarisInvoices)
            .WithOne(i => i.Payment)
            .HasForeignKey(i => i.PaymentId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderAnimator>()
            .HasOne(a => a.BirthdayOrder)
            .WithMany(o => o.OrderAnimators)
            .HasForeignKey(a => a.BirthdayOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<OrderAnimator>()
            .HasOne(a => a.AppUser)
            .WithMany()
            .HasForeignKey(a => a.AppUserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<FoodEntry>()
            .HasOne(f => f.BirthdayOrder)
            .WithMany(o => o.FoodEntries)
            .HasForeignKey(f => f.BirthdayOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<CakeEntry>()
            .HasOne(c => c.BirthdayOrder)
            .WithMany(o => o.CakeEntries)
            .HasForeignKey(c => c.BirthdayOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ExtraOptionEntry>()
            .HasOne(e => e.BirthdayOrder)
            .WithMany(o => o.ExtraOptionEntries)
            .HasForeignKey(e => e.BirthdayOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ExtraCelebrant>()
            .HasOne(e => e.BirthdayOrder)
            .WithOne(o => o.ExtraCelebrant)
            .HasForeignKey<ExtraCelebrant>(e => e.BirthdayOrderId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ExtraAnimator>()
            .HasOne(e => e.BirthdayOrder)
            .WithOne(o => o.ExtraAnimator)
            .HasForeignKey<ExtraAnimator>(e => e.BirthdayOrderId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
