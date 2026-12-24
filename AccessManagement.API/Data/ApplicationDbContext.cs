using AccessManagement.API.Models;
using Microsoft.EntityFrameworkCore;

namespace AccessManagement.API.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Asset> Assets => Set<Asset>();
    public DbSet<AccessRequest> AccessRequests => Set<AccessRequest>();
    public DbSet<UserAssetAccess> UserAssetAccesses => Set<UserAssetAccess>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Primary key configuration
        modelBuilder.Entity<AccessRequest>()
            .HasKey(r => r.RequestId);

        modelBuilder.Entity<UserAssetAccess>()
    .HasKey(a => a.AccessId);

        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();

        modelBuilder.Entity<Asset>()
            .HasOne(a => a.FirstApprover)
            .WithMany()
            .HasForeignKey(a => a.FirstApproverId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Asset>()
            .HasOne(a => a.SecondApprover)
            .WithMany()
            .HasForeignKey(a => a.SecondApproverId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<AccessRequest>()
            .HasOne(r => r.Requester)
            .WithMany()
            .HasForeignKey(r => r.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<AccessRequest>()
            .HasOne(r => r.Asset)
            .WithMany()
            .HasForeignKey(r => r.AssetId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<UserAssetAccess>()
            .HasOne(a => a.User)
            .WithMany()
            .HasForeignKey(a => a.UserId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<UserAssetAccess>()
            .HasOne(a => a.Asset)
            .WithMany()
            .HasForeignKey(a => a.AssetId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<UserAssetAccess>()
     .HasIndex(a => new { a.UserId, a.AssetId })
     .IsUnique()
     .HasFilter("[IsActive] = 1");

        modelBuilder.Entity<AccessRequest>()
            .HasIndex(r => new { r.UserId, r.AssetId, r.RequestStatus });

    }
}
