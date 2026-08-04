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

        // ── User ──────────────────────────────────────────────────────────
        modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
        modelBuilder.Entity<User>().HasIndex(u => u.Email).IsUnique();
        modelBuilder.Entity<User>().HasIndex(u => u.RefreshToken).IsUnique();

        modelBuilder.Entity<User>()
            .HasOne(u => u.Detail)
            .WithOne(d => d.User)
            .HasForeignKey<UserDetail>(d => d.UserId)
            .OnDelete(DeleteBehavior.Cascade);

        // ── Comment ───────────────────────────────────────────────────────
        modelBuilder.Entity<Comment>().HasIndex(c => c.Url);

        // Threaded yorum desteği: Self-referencing ilişki
        // Cascade delete RESTRICT — ana yorum silinince reply'lar otomatik silinmez,
        // çünkü PostgreSQL birden fazla cascade path'e izin vermez.
        modelBuilder.Entity<Comment>()
            .HasOne(c => c.ParentComment)
            .WithMany(c => c.Replies)
            .HasForeignKey(c => c.ParentCommentId)
            .OnDelete(DeleteBehavior.Restrict)
            .IsRequired(false);

        // ── Reaction ──────────────────────────────────────────────────────
        // Bir kullanıcı bir yoruma yalnızca bir reaction verebilir
        modelBuilder.Entity<Reaction>().HasIndex(r => new { r.UserId, r.CommentId }).IsUnique();

        // Comment → Reactions ilişkisi: yorum silinince reactionlar da silinir
        modelBuilder.Entity<Reaction>()
            .HasOne(r => r.Comment)
            .WithMany(c => c.Reactions)
            .HasForeignKey(r => r.CommentId)
            .OnDelete(DeleteBehavior.Cascade);

        // ── OutboxMessage ─────────────────────────────────────────────────
        modelBuilder.Entity<OutboxMessage>().HasIndex(o => o.ProcessedAt);
    }
}
