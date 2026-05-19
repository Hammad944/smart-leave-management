using HRLeaves.Data;
using HRLeaves.DTOs;
using HRLeaves.Models;
using Microsoft.EntityFrameworkCore;

namespace HRLeaves.Services
{
    public class EmployeeService(
        AppDbContext db,
        ILeaveBalanceService balanceService,
        ILeaveRequestService requestService
        ) : IEmployeeService
    {
        private static EmployeeDto MapToDto(Employee e) =>
        new(e.Id, e.Name, e.Email, e.Department, e.HireDate);

        public async Task<IEnumerable<EmployeeDto>> GetAllAsync() =>
            (await db.Employees.ToListAsync()).Select(MapToDto);

        public async Task<EmployeeDto?> GetByIdAsync(int id)
        {
            var e = await db.Employees.FindAsync(id);
            return e is null ? null : MapToDto(e);
        }

        public async Task<EmployeeDto> CreateAsync(CreateEmployeeDto dto)
        {
            var employee = new Employee
            {
                Name = dto.Name,
                Email = dto.Email,
                Department = dto.Department,
                HireDate = dto.HireDate
            };
            db.Employees.Add(employee);
            await db.SaveChangesAsync();

            // Initialize leave balances for current year
            var leaveTypes = await db.LeaveTypes.Where(lt => lt.IsActive).ToListAsync();
            var year = DateTime.UtcNow.Year;
            foreach (var lt in leaveTypes)
            {
                db.LeaveBalances.Add(new LeaveBalance
                {
                    EmployeeId = employee.Id,
                    LeaveTypeId = lt.Id,
                    TotalDays = lt.DefaultDays,
                    UsedDays = 0,
                    PendingDays = 0,
                    Year = year,
                    LastUpdated = DateTime.UtcNow
                });
            }
            await db.SaveChangesAsync();
            return MapToDto(employee);
        }
        public async Task<DashboardSummaryDto?> GetDashboardAsync(int employeeId)
        {
            var employee = await db.Employees.FindAsync(employeeId);
            if (employee is null) return null;

            var balances = await balanceService.GetByEmployeeAsync(employeeId, DateTime.UtcNow.Year);
            var filter = new LeaveRequestFilterDto(employeeId, null, null, null, null, "startdate", "desc");
            var requests = (await requestService.GetAllAsync(filter)).Take(10).ToList();

            return new DashboardSummaryDto(employee.Id, employee.Name, balances.ToList(), requests);
        }
    }
    // ── Leave Balance Service ─────────────────────────────────────────────────────
    public class LeaveBalanceService(AppDbContext db) : ILeaveBalanceService
    {
        private static LeaveBalanceDto MapToDto(LeaveBalance b) => new(
            b.Id, b.EmployeeId, b.Employee?.Name ?? "",
            b.LeaveTypeId, b.LeaveType?.Name ?? "",
            b.TotalDays, b.UsedDays, b.PendingDays, b.RemainingDays, b.Year);

        private IQueryable<LeaveBalance> BaseQuery() =>
            db.LeaveBalances.Include(b => b.Employee).Include(b => b.LeaveType);

        public async Task<IEnumerable<LeaveBalanceDto>> GetByEmployeeAsync(int employeeId, int? year = null)
        {
            var q = BaseQuery().Where(b => b.EmployeeId == employeeId);
            if (year.HasValue) q = q.Where(b => b.Year == year.Value);
            return (await q.ToListAsync()).Select(MapToDto);
        }

        public async Task<IEnumerable<LeaveBalanceDto>> GetAllAsync(int? year = null)
        {
            var q = BaseQuery().AsQueryable();
            if (year.HasValue) q = q.Where(b => b.Year == year.Value);
            return (await q.ToListAsync()).Select(MapToDto);
        }
    }
    // ── Leave Settlement Service ──────────────────────────────────────────────────
    public class LeaveSettlementService(AppDbContext db) : ILeaveSettlementService
    {
        public async Task<IEnumerable<LeaveSettlementDto>> GetAllAsync(int? employeeId = null)
        {
            var q = db.LeaveSettlements
                .Include(s => s.Employee)
                .Include(s => s.LeaveType)
                .AsQueryable();
            if (employeeId.HasValue) q = q.Where(s => s.EmployeeId == employeeId.Value);
            return (await q.OrderByDescending(s => s.SettledAt).ToListAsync())
                .Select(s => new LeaveSettlementDto(
                    s.Id, s.EmployeeId, s.Employee?.Name ?? "",
                    s.LeaveTypeId, s.LeaveType?.Name ?? "",
                    s.Year, s.AdjustmentDays, s.Note, s.SettledAt, s.SettledBy));
        }

        public async Task<LeaveSettlementDto> CreateAsync(CreateLeaveSettlementDto dto)
        {
            var settlement = new LeaveSettlement
            {
                EmployeeId = dto.EmployeeId,
                LeaveTypeId = dto.LeaveTypeId,
                Year = dto.Year,
                AdjustmentDays = dto.AdjustmentDays,
                Note = dto.Note,
                SettledBy = dto.SettledBy,
                SettledAt = DateTime.UtcNow
            };
            db.LeaveSettlements.Add(settlement);

            // Adjust the balance
            var balance = await db.LeaveBalances.FirstOrDefaultAsync(b =>
                b.EmployeeId == dto.EmployeeId &&
                b.LeaveTypeId == dto.LeaveTypeId &&
                b.Year == dto.Year);
            if (balance is not null)
            {
                balance.TotalDays += dto.AdjustmentDays;
                if (balance.TotalDays < 0) balance.TotalDays = 0;
                balance.LastUpdated = DateTime.UtcNow;
            }

            await db.SaveChangesAsync();
            await db.Entry(settlement).Reference(s => s.Employee).LoadAsync();
            await db.Entry(settlement).Reference(s => s.LeaveType).LoadAsync();

            return new LeaveSettlementDto(
                settlement.Id, settlement.EmployeeId, settlement.Employee?.Name ?? "",
                settlement.LeaveTypeId, settlement.LeaveType?.Name ?? "",
                settlement.Year, settlement.AdjustmentDays, settlement.Note,
                settlement.SettledAt, settlement.SettledBy);
        }
    }
}
