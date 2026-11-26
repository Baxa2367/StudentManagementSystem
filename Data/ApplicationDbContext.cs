using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using StudentManagementSystem.Models;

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

        public DbSet<AdminActivity> AdminActivities =>
            Set<AdminActivity>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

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
        }
    }
}