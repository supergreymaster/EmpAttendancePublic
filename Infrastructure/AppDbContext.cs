using Microsoft.EntityFrameworkCore;
using EmpAttendance.Domain.Entities;

namespace EmpAttendance.Infrastructure
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Attendance> Attendances { get; set; }
        public DbSet<Department> Departments { get; set; }
        public DbSet<DepartmentLink> DepartmentLinks { get; set; }
        public DbSet<Position> Positions { get; set; }
        public DbSet<TypeAttendance> TypeAttendances { get; set; }
        public DbSet<Worker> Workers { get; set; }

        protected override void OnModelCreating(ModelBuilder b)
        {
            base.OnModelCreating(b);

            /*–– точность decimal ––*/
            b.Entity<Position>()
               .Property(p => p.RateHour)
               .HasPrecision(18, 2);

            /*–– Worker ↔ Position / Department / Employer (Restrict) ––*/
            b.Entity<Worker>()
               .HasOne(w => w.Position)
               .WithMany(p => p.Workers)
               .HasForeignKey(w => w.PositionId)
               .OnDelete(DeleteBehavior.Restrict);

            b.Entity<Worker>()
               .HasOne(w => w.Department)
               .WithMany(d => d.Workers)
               .HasForeignKey(w => w.DepartmentId)
               .OnDelete(DeleteBehavior.Restrict);


            /*–– Attendance ↔ Worker ––*/
            b.Entity<Attendance>()
               .HasOne(a => a.Worker)
               .WithMany(w => w.Attendances)
               .HasForeignKey(a => a.WorkerId)
               .OnDelete(DeleteBehavior.Restrict);

            /*–– Department hierarchy через Link ––*/
            b.Entity<DepartmentLink>()
               .HasOne(l => l.Department)
               .WithMany(d => d.ChildLinks)
               .HasForeignKey(l => l.DepartmentId)
               .OnDelete(DeleteBehavior.Restrict);

            b.Entity<DepartmentLink>()
               .HasOne(l => l.SuperiorDepartment)
               .WithMany(d => d.ParentLinks)
               .HasForeignKey(l => l.SuperiorDepartmentId)
               .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
