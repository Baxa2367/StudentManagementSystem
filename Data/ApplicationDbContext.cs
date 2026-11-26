
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Models;
using StudentManagementSystem.Models.Community;

namespace StudentManagementSystem.Data
{
    public class ApplicationDbContext
        : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<AdminActivity> AdminActivities => Set<AdminActivity>();

        // Community
        public DbSet<NewsArticle> NewsArticles => Set<NewsArticle>();

        public DbSet<ForumPost> ForumPosts => Set<ForumPost>();

        public DbSet<ForumComment> ForumComments => Set<ForumComment>();

        public DbSet<PostReaction> PostReactions => Set<PostReaction>();

        public DbSet<UniversityEvent> UniversityEvents => Set<UniversityEvent>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Admin activity
            builder.Entity<AdminActivity>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.AdminId)
                    .HasMaxLength(450)
                    .IsRequired();

                entity.Property(x => x.AdminEmail)
                    .HasMaxLength(256)
                    .IsRequired();

                entity.Property(x => x.Action)
                    .HasMaxLength(100)
                    .IsRequired();

                entity.Property(x => x.TargetUserId)
                    .HasMaxLength(450)
                    .IsRequired();

                entity.Property(x => x.TargetUserEmail)
                    .HasMaxLength(256)
                    .IsRequired();

                entity.Property(x => x.Description)
                    .HasMaxLength(1000)
                    .IsRequired();

                entity.HasIndex(x => x.CreatedAt);
                entity.HasIndex(x => x.AdminId);
            });

            // News articles
            builder.Entity<NewsArticle>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Title)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(x => x.Summary)
                    .HasMaxLength(500)
                    .IsRequired();

                entity.Property(x => x.Content)
                    .IsRequired();

                entity.Property(x => x.Category)
                    .HasMaxLength(80)
                    .IsRequired();

                entity.Property(x => x.AuthorEmail)
                    .HasMaxLength(256);

                entity.HasIndex(x => x.CreatedAt);
                entity.HasIndex(x => x.IsPublished);
                entity.HasIndex(x => x.IsPinned);

                entity.HasOne<ApplicationUser>()
                    .WithMany()
                    .HasForeignKey(x => x.AuthorId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Forum posts
            builder.Entity<ForumPost>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Title)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(x => x.Content)
                    .HasMaxLength(10000)
                    .IsRequired();

                entity.Property(x => x.Category)
                    .HasMaxLength(80)
                    .IsRequired();

                entity.Property(x => x.AuthorEmail)
                    .HasMaxLength(256);

                entity.HasIndex(x => x.CreatedAt);
                entity.HasIndex(x => x.Category);
                entity.HasIndex(x => x.IsPinned);

                entity.HasOne<ApplicationUser>()
                    .WithMany()
                    .HasForeignKey(x => x.AuthorId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            // Forum comments
            builder.Entity<ForumComment>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Content)
                    .HasMaxLength(3000)
                    .IsRequired();

                entity.Property(x => x.AuthorEmail)
                    .HasMaxLength(256);

                entity.HasOne(x => x.ForumPost)
                    .WithMany(x => x.Comments)
                    .HasForeignKey(x => x.ForumPostId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(x => x.ParentComment)
                    .WithMany(x => x.Replies)
                    .HasForeignKey(x => x.ParentCommentId)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne<ApplicationUser>()
                    .WithMany()
                    .HasForeignKey(x => x.AuthorId)
                    .OnDelete(DeleteBehavior.SetNull);

                entity.HasIndex(x => x.ForumPostId);
                entity.HasIndex(x => x.ParentCommentId);
            });

            // Post reactions
            builder.Entity<PostReaction>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.UserId)
                    .HasMaxLength(450)
                    .IsRequired();

                entity.HasOne(x => x.ForumPost)
                    .WithMany(x => x.Reactions)
                    .HasForeignKey(x => x.ForumPostId)
                    .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne<ApplicationUser>()
                    .WithMany()
                    .HasForeignKey(x => x.UserId)
                    .OnDelete(DeleteBehavior.Cascade);

                // One reaction per user per topic
                entity.HasIndex(x => new { x.ForumPostId, x.UserId })
                    .IsUnique();
            });

            // University events
            builder.Entity<UniversityEvent>(entity =>
            {
                entity.HasKey(x => x.Id);

                entity.Property(x => x.Title)
                    .HasMaxLength(200)
                    .IsRequired();

                entity.Property(x => x.Description)
                    .HasMaxLength(5000)
                    .IsRequired();

                entity.Property(x => x.Location)
                    .HasMaxLength(200);

                entity.Property(x => x.AuthorEmail)
                    .HasMaxLength(256);

                entity.HasIndex(x => x.StartsAt);
                entity.HasIndex(x => x.IsPublished);

                entity.HasOne<ApplicationUser>()
                    .WithMany()
                    .HasForeignKey(x => x.AuthorId)
                    .OnDelete(DeleteBehavior.SetNull);
            });
        }
    }
}
