using EmpAttendance.Auth.Domain;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace EmpAttendance.Auth.Infrastructure;

public class AuthDbContext : IdentityDbContext<AppUser, IdentityRole<int>, int>
{
    public AuthDbContext(DbContextOptions<AuthDbContext> options) : base(options) { }
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        base.OnModelCreating(b);
        b.HasDefaultSchema("auth"); // опционально, чтобы всё в схеме auth
        b.Entity<AppUser>(e => e.ToTable("Users"));
        b.Entity<IdentityRole<int>>(e => e.ToTable("Roles"));
        b.Entity<IdentityUserRole<int>>(e => e.ToTable("UserRoles"));
        b.Entity<IdentityUserLogin<int>>(e => e.ToTable("UserLogins"));
        b.Entity<IdentityUserClaim<int>>(e => e.ToTable("UserClaims"));
        b.Entity<IdentityRoleClaim<int>>(e => e.ToTable("RoleClaims"));
        b.Entity<IdentityUserToken<int>>(e => e.ToTable("UserTokens"));

        b.Entity<RefreshToken>(e =>
        {
            e.ToTable("RefreshTokens");
            e.HasIndex(x => x.Token).IsUnique();
            e.HasOne(x => x.AppUser).WithMany(u => u.RefreshTokens).HasForeignKey(x => x.AppUserId);
        });
    }
}
