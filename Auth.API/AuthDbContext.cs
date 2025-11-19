using EmpAttendance.Auth.Api.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace EmpAttendance.Auth.Api
{
    public class AuthDbContext : DbContext
    {
        public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options) { }

        public DbSet<User> Users => Set<User>();
        public DbSet<Role> Roles => Set<Role>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Role>(entity =>
            {
                entity.ToTable("Roles");
                entity.HasKey(r => r.Id);

                entity.Property(r => r.Name).HasMaxLength(50).IsRequired();
                entity.HasIndex(r => r.Name).IsUnique();

                entity.Property(r => r.Description).HasMaxLength(255);
                entity.Property(r => r.CreateAt).IsRequired();
                entity.Property(r => r.CreateBy).HasMaxLength(100);

                entity.HasQueryFilter(r => r.DeleteAt == null);
            });

            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");
                entity.HasKey(u => u.Id);

                entity.Property(u => u.Username).HasMaxLength(100).IsRequired();
                entity.Property(u => u.Email).HasMaxLength(256).IsRequired();
                entity.Property(u => u.Login).HasMaxLength(100).IsRequired();
                entity.Property(u => u.Password).HasMaxLength(512).IsRequired();
                entity.Property(u => u.CreateAt).IsRequired();
                entity.Property(u => u.CreateBy).HasMaxLength(100);

                entity.HasIndex(u => u.Email).IsUnique();
                entity.HasIndex(u => u.Login).IsUnique();

                entity.Property(u => u.RoleID).HasColumnName("RoleID");

                entity.HasOne(u => u.Role)
                      .WithMany(r => r.Users)
                      .HasForeignKey(u => u.RoleID)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasQueryFilter(u => u.DeleteAt == null);
            });
        }
    }
}
