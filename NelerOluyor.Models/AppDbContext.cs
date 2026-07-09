using Microsoft.EntityFrameworkCore;
using NelerOluyor.Models.Entities;

namespace NelerOluyor.Models;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; } = null!;
    public DbSet<UserDetail> UserDetails { get; set; } = null!;
    public DbSet<Comment> Comments { get; set; } = null!;
    public DbSet<Reaction> Reactions { get; set; } = null!;
    public DbSet<Notification> Notifications { get; set; } = null!;
    public DbSet<OutboxMessage> OutboxMessages { get; set; } = null!;
    public DbSet<BannedIp> BannedIps { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        
        // Setup table configs
        modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
        modelBuilder.Entity<User>().HasIndex(u => u.RefreshToken).IsUnique();
        
        modelBuilder.Entity<User>()
            .HasOne(u => u.Detail)
            .WithOne(d => d.User)
            .HasForeignKey<UserDetail>(d => d.UserId)
            .OnDelete(DeleteBehavior.Cascade);
        
        modelBuilder.Entity<Comment>().HasIndex(c => c.Url);
        modelBuilder.Entity<Reaction>().HasIndex(r => new { r.UserId, r.CommentId }).IsUnique();
        
        modelBuilder.Entity<OutboxMessage>().HasIndex(o => o.ProcessedAt);
    }
}
