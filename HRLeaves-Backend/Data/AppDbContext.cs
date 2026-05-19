using HRLeaves.Models;
using Microsoft.EntityFrameworkCore;

namespace HRLeaves.Data
{

    public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
    {
        public DbSet<Employee> Employees => Set<Employee>();
        public DbSet<LeaveType> LeaveTypes => Set<LeaveType>();
        public DbSet<LeaveBalance> LeaveBalances => Set<LeaveBalance>();
        public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();
        public DbSet<LeaveSettlement> LeaveSettlements => Set<LeaveSettlement>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ── Employee ─────────────────────────────────────────────────────────
            modelBuilder.Entity<Employee>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Name).HasMaxLength(150).IsRequired();
                e.Property(x => x.Email).HasMaxLength(200).IsRequired();
                e.HasIndex(x => x.Email).IsUnique();
                e.Property(x => x.Department).HasMaxLength(100);
            });

            // ── LeaveType ────────────────────────────────────────────────────────
            modelBuilder.Entity<LeaveType>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Name).HasMaxLength(100).IsRequired();
                e.Property(x => x.Description).HasMaxLength(500);
                e.Property(x => x.AccrualRatePerMonth).HasPrecision(5, 2);
            });

            // ── LeaveBalance ─────────────────────────────────────────────────────
            modelBuilder.Entity<LeaveBalance>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.TotalDays).HasPrecision(7, 2);
                e.Property(x => x.UsedDays).HasPrecision(7, 2);
                e.Property(x => x.PendingDays).HasPrecision(7, 2);
                e.Ignore(x => x.RemainingDays);

                e.HasOne(x => x.Employee).WithMany(x => x.LeaveBalances)
                 .HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(x => x.LeaveType).WithMany(x => x.LeaveBalances)
                 .HasForeignKey(x => x.LeaveTypeId).OnDelete(DeleteBehavior.Restrict);

                e.HasIndex(x => new { x.EmployeeId, x.LeaveTypeId, x.Year }).IsUnique();
            });

            // ── LeaveRequest ─────────────────────────────────────────────────────
            modelBuilder.Entity<LeaveRequest>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Reason).HasMaxLength(1000);
                e.Property(x => x.RejectionComment).HasMaxLength(500);
                e.Property(x => x.ApprovedBy).HasMaxLength(150);

                e.HasOne(x => x.Employee).WithMany(x => x.LeaveRequests)
                 .HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(x => x.LeaveType).WithMany(x => x.LeaveRequests)
                 .HasForeignKey(x => x.LeaveTypeId).OnDelete(DeleteBehavior.Restrict);
            });

            // ── LeaveSettlement ──────────────────────────────────────────────────
            modelBuilder.Entity<LeaveSettlement>(e =>
            {
                e.HasKey(x => x.Id);
                e.Property(x => x.Note).HasMaxLength(500);
                e.Property(x => x.SettledBy).HasMaxLength(150);
                e.Property(x => x.AdjustmentDays).HasPrecision(7, 2);

                e.HasOne(x => x.Employee).WithMany()
                 .HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(x => x.LeaveType).WithMany()
                 .HasForeignKey(x => x.LeaveTypeId).OnDelete(DeleteBehavior.Restrict);
            });

            // ── Seed Data ────────────────────────────────────────────────────────
            modelBuilder.Entity<LeaveType>().HasData(
                new LeaveType { Id = 1, Name = "Annual Leave", Description = "Yearly vacation entitlement", DefaultDays = 20, IsAccrued = false, AccrualRatePerMonth = 0, IsActive = true },
                new LeaveType { Id = 2, Name = "Vacation", Description = "Accrued vacation time", DefaultDays = 15, IsAccrued = true, AccrualRatePerMonth = 1.25m, IsActive = true },
                new LeaveType { Id = 3, Name = "Sick Leave", Description = "Medical leave", DefaultDays = 10, IsAccrued = false, AccrualRatePerMonth = 0, IsActive = true },
                new LeaveType { Id = 4, Name = "Maternity Leave", Description = "Maternity entitlement", DefaultDays = 90, IsAccrued = false, AccrualRatePerMonth = 0, IsActive = true },
                new LeaveType { Id = 5, Name = "Casual Leave", Description = "Casual / personal leave", DefaultDays = 7, IsAccrued = false, AccrualRatePerMonth = 0, IsActive = true }
            );

            modelBuilder.Entity<Employee>().HasData(
                new Employee { Id = 1, Name = "Alice Johnson", Email = "alice@hrleaves.com", Department = "Engineering", HireDate = new DateTime(2021, 3, 15) },
                new Employee { Id = 2, Name = "Bob Smith", Email = "bob@hrleaves.com", Department = "Marketing", HireDate = new DateTime(2020, 7, 1) },
                new Employee { Id = 3, Name = "Carol White", Email = "carol@hrleaves.com", Department = "HR", HireDate = new DateTime(2019, 1, 10) }
            );

            modelBuilder.Entity<LeaveBalance>().HasData(
                new LeaveBalance { Id = 1, EmployeeId = 1, LeaveTypeId = 1, TotalDays = 20, UsedDays = 5, PendingDays = 0, Year = 2025, LastUpdated = new DateTime(2025, 1, 1) },
                new LeaveBalance { Id = 2, EmployeeId = 1, LeaveTypeId = 3, TotalDays = 10, UsedDays = 2, PendingDays = 0, Year = 2025, LastUpdated = new DateTime(2025, 1, 1) },
                new LeaveBalance { Id = 3, EmployeeId = 2, LeaveTypeId = 1, TotalDays = 20, UsedDays = 8, PendingDays = 2, Year = 2025, LastUpdated = new DateTime(2025, 1, 1) },
                new LeaveBalance { Id = 4, EmployeeId = 2, LeaveTypeId = 5, TotalDays = 7, UsedDays = 3, PendingDays = 0, Year = 2025, LastUpdated = new DateTime(2025, 1, 1) },
                new LeaveBalance { Id = 5, EmployeeId = 3, LeaveTypeId = 1, TotalDays = 20, UsedDays = 0, PendingDays = 0, Year = 2025, LastUpdated = new DateTime(2025, 1, 1) },
                new LeaveBalance { Id = 6, EmployeeId = 3, LeaveTypeId = 4, TotalDays = 90, UsedDays = 0, PendingDays = 0, Year = 2025, LastUpdated = new DateTime(2025, 1, 1) }
            );
        }
    }
}

