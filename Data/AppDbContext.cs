using Microsoft.EntityFrameworkCore;
using IFJournal.API.Models;
using IFJournal.API.Infrastructure.Data;

namespace IFJournal.API.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<Role> Roles { get; set; }
    public DbSet<Permission> Permissions { get; set; }
    public DbSet<UserRole> UserRoles { get; set; }
    public DbSet<RolePermission> RolePermissions { get; set; }

    public DbSet<Institution> Institutions { get; set; }
    public DbSet<Campus> Campuses { get; set; }
    public DbSet<Course> Courses { get; set; }
    public DbSet<InviteCode> InviteCodes { get; set; }

    public DbSet<UserProfile> UserProfiles { get; set; }
    public DbSet<UserInterest> UserInterests { get; set; }

    public DbSet<NewsArticle> NewsArticles { get; set; }
    public DbSet<NewsArea> NewsAreas { get; set; }
    public DbSet<NewsLike> NewsLikes { get; set; }
    public DbSet<NewsComment> NewsComments { get; set; }

    public DbSet<CommunityPost> CommunityPosts { get; set; }
    public DbSet<PostTag> PostTags { get; set; }
    public DbSet<PostLike> PostLikes { get; set; }
    public DbSet<CommunityComment> CommunityComments { get; set; }

    public DbSet<Event> Events { get; set; }
    public DbSet<EventSubscription> EventSubscriptions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Composite Keys
        modelBuilder.Entity<UserRole>().HasKey(ur => new { ur.UserId, ur.RoleId });
        modelBuilder.Entity<RolePermission>().HasKey(rp => new { rp.RoleId, rp.PermissionId });
        modelBuilder.Entity<NewsLike>().HasKey(nl => new { nl.NewsArticleId, nl.UserId });
        modelBuilder.Entity<PostLike>().HasKey(pl => new { pl.CommunityPostId, pl.UserId });
        modelBuilder.Entity<EventSubscription>().HasKey(es => new { es.EventId, es.UserId });
        modelBuilder.Entity<UserInterest>().HasKey(ui => new { ui.UserProfileId, ui.InterestAreaId });

        // Relationships
        modelBuilder.Entity<User>()
            .HasOne(u => u.Profile)
            .WithOne(p => p.User)
            .HasForeignKey<UserProfile>(p => p.UserId);

        modelBuilder.Entity<InviteCode>()
            .HasIndex(i => i.Code)
            .IsUnique();

        // Enum/Data seeding could go here
    }
}
