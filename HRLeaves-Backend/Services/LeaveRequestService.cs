using HRLeaves.Data;
using HRLeaves.DTOs;
using HRLeaves.Models;
using Microsoft.EntityFrameworkCore;
using System.Text;

namespace HRLeaves.Services
{
    public class LeaveRequestService(AppDbContext db) : ILeaveRequestService
    {
        // ── Helpers ──────────────────────────────────────────────────────────────
        private static int CalculateWorkingDays(DateTime start, DateTime end)
        {
            int days = 0;
            for (var d = start.Date; d <= end.Date; d = d.AddDays(1))
                if (d.DayOfWeek != DayOfWeek.Saturday && d.DayOfWeek != DayOfWeek.Sunday)
                    days++;
            return days;
        }

        private static LeaveRequestDto MapToDto(LeaveRequest r) => new(
            r.Id, r.EmployeeId, r.Employee?.Name ?? "",
            r.LeaveTypeId, r.LeaveType?.Name ?? "",
            r.StartDate, r.EndDate, r.DaysRequested, r.Reason,
            r.Status.ToString(), r.RejectionComment, r.ApprovedBy, r.CreatedAt);

        private IQueryable<LeaveRequest> BaseQuery() =>
            db.LeaveRequests
              .Include(r => r.Employee)
              .Include(r => r.LeaveType);

        // ── Validation ───────────────────────────────────────────────────────────
        private async Task<string?> ValidateRequestAsync(
            int employeeId, int leaveTypeId,
            DateTime startDate, DateTime endDate,
            int? excludeRequestId = null)
        {
            if (startDate.Date > endDate.Date)
                return "StartDate must be on or before EndDate.";

            var days = CalculateWorkingDays(startDate, endDate);
            if (days == 0)
                return "No working days in the selected range.";

            // Overlap check
            var overlapQuery = db.LeaveRequests
                .Where(r => r.EmployeeId == employeeId
                         && r.Status != LeaveStatus.Cancelled
                         && r.Status != LeaveStatus.Rejected
                         && r.StartDate.Date <= endDate.Date
                         && r.EndDate.Date >= startDate.Date);
            if (excludeRequestId.HasValue)
                overlapQuery = overlapQuery.Where(r => r.Id != excludeRequestId.Value);
            if (await overlapQuery.AnyAsync())
                return "An existing leave request overlaps with the selected dates.";

            // Balance check
            var balance = await db.LeaveBalances.FirstOrDefaultAsync(b =>
                b.EmployeeId == employeeId &&
                b.LeaveTypeId == leaveTypeId &&
                b.Year == startDate.Year);

            if (balance is null)
                return "No leave balance found for the selected leave type this year.";

            if (balance.RemainingDays < days)
                return $"Insufficient leave balance. Available: {balance.RemainingDays} days, Requested: {days} days.";

            return null;
        }
        // ── CRUD ─────────────────────────────────────────────────────────────────
        public async Task<IEnumerable<LeaveRequestDto>> GetAllAsync(LeaveRequestFilterDto filter)
        {
            var query = BaseQuery();

            if (filter.EmployeeId.HasValue)
                query = query.Where(r => r.EmployeeId == filter.EmployeeId);
            if (filter.LeaveTypeId.HasValue)
                query = query.Where(r => r.LeaveTypeId == filter.LeaveTypeId);
            if (!string.IsNullOrWhiteSpace(filter.Status) &&
                Enum.TryParse<LeaveStatus>(filter.Status, true, out var status))
                query = query.Where(r => r.Status == status);
            if (filter.StartDate.HasValue)
                query = query.Where(r => r.StartDate >= filter.StartDate.Value);
            if (filter.EndDate.HasValue)
                query = query.Where(r => r.EndDate <= filter.EndDate.Value);

            // Sorting
            query = (filter.SortBy?.ToLower(), filter.SortDirection?.ToLower()) switch
            {
                ("startdate", "desc") => query.OrderByDescending(r => r.StartDate),
                ("startdate", _) => query.OrderBy(r => r.StartDate),
                ("days", "desc") => query.OrderByDescending(r => r.DaysRequested),
                ("days", _) => query.OrderBy(r => r.DaysRequested),
                ("status", "desc") => query.OrderByDescending(r => r.Status),
                ("status", _) => query.OrderBy(r => r.Status),
                _ => query.OrderByDescending(r => r.CreatedAt)
            };

            return (await query.ToListAsync()).Select(MapToDto);
        }

        public async Task<LeaveRequestDto?> GetByIdAsync(int id)
        {
            var r = await BaseQuery().FirstOrDefaultAsync(x => x.Id == id);
            return r is null ? null : MapToDto(r);
        }
        public async Task<(LeaveRequestDto? request, string? error)> CreateAsync(CreateLeaveRequestDto dto)
        {
            var error = await ValidateRequestAsync(dto.EmployeeId, dto.LeaveTypeId, dto.StartDate, dto.EndDate);
            if (error is not null) return (null, error);

            var days = CalculateWorkingDays(dto.StartDate, dto.EndDate);

            var request = new LeaveRequest
            {
                EmployeeId = dto.EmployeeId,
                LeaveTypeId = dto.LeaveTypeId,
                StartDate = dto.StartDate.Date,
                EndDate = dto.EndDate.Date,
                DaysRequested = days,
                Reason = dto.Reason,
                Status = LeaveStatus.Pending,
                CreatedAt = DateTime.UtcNow
            };
            db.LeaveRequests.Add(request);

            // Reserve pending days in balance
            var balance = await db.LeaveBalances.FirstOrDefaultAsync(b =>
                b.EmployeeId == dto.EmployeeId &&
                b.LeaveTypeId == dto.LeaveTypeId &&
                b.Year == dto.StartDate.Year);
            if (balance is not null)
            {
                balance.PendingDays += days;
                balance.LastUpdated = DateTime.UtcNow;
            }

            await db.SaveChangesAsync();
            await db.Entry(request).Reference(r => r.Employee).LoadAsync();
            await db.Entry(request).Reference(r => r.LeaveType).LoadAsync();
            return (MapToDto(request), null);
        }
        public async Task<(LeaveRequestDto? request, string? error)> ApproveRejectAsync(int id, ApproveRejectDto dto)
        {
            var request = await BaseQuery().FirstOrDefaultAsync(r => r.Id == id);
            if (request is null) return (null, "Request not found.");
            if (request.Status != LeaveStatus.Pending) return (null, "Only pending requests can be approved or rejected.");

            var balance = await db.LeaveBalances.FirstOrDefaultAsync(b =>
                b.EmployeeId == request.EmployeeId &&
                b.LeaveTypeId == request.LeaveTypeId &&
                b.Year == request.StartDate.Year);

            if (dto.Approve)
            {
                request.Status = LeaveStatus.Approved;
                request.ApprovedBy = dto.ApprovedBy;
                if (balance is not null)
                {
                    balance.PendingDays -= request.DaysRequested;
                    balance.UsedDays += request.DaysRequested;
                    balance.LastUpdated = DateTime.UtcNow;
                }
            }
            else
            {
                request.Status = LeaveStatus.Rejected;
                request.RejectionComment = dto.RejectionComment;
                if (balance is not null)
                {
                    balance.PendingDays -= request.DaysRequested;
                    balance.LastUpdated = DateTime.UtcNow;
                }
            }

            request.UpdatedAt = DateTime.UtcNow;
            await db.SaveChangesAsync();
            return (MapToDto(request), null);
        }
        public async Task<(List<LeaveRequestDto> results, string? error)> BulkApproveRejectAsync(BulkApproveRejectDto dto)
        {
            var results = new List<LeaveRequestDto>();
            foreach (var id in dto.RequestIds)
            {
                var (req, _) = await ApproveRejectAsync(id, new ApproveRejectDto(dto.Approve, dto.RejectionComment, dto.ApprovedBy));
                if (req is not null) results.Add(req);
            }
            return (results, null);
        }

        public async Task<bool> CancelAsync(int id)
        {
            var request = await BaseQuery().FirstOrDefaultAsync(r => r.Id == id);
            if (request is null || request.Status == LeaveStatus.Approved) return false;

            var wasDeducted = request.Status == LeaveStatus.Pending;
            request.Status = LeaveStatus.Cancelled;
            request.UpdatedAt = DateTime.UtcNow;

            if (wasDeducted)
            {
                var balance = await db.LeaveBalances.FirstOrDefaultAsync(b =>
                    b.EmployeeId == request.EmployeeId &&
                    b.LeaveTypeId == request.LeaveTypeId &&
                    b.Year == request.StartDate.Year);
                if (balance is not null)
                {
                    balance.PendingDays -= request.DaysRequested;
                    balance.LastUpdated = DateTime.UtcNow;
                }
            }

            await db.SaveChangesAsync();
            return true;
        }

        public async Task<byte[]> ExportToCsvAsync(LeaveRequestFilterDto filter)
        {
            var requests = await GetAllAsync(filter);
            var sb = new StringBuilder();
            sb.AppendLine("Id,Employee,LeaveType,StartDate,EndDate,Days,Status,Reason,ApprovedBy,CreatedAt");
            foreach (var r in requests)
                sb.AppendLine($"{r.Id},{r.EmployeeName},{r.LeaveTypeName},{r.StartDate:yyyy-MM-dd},{r.EndDate:yyyy-MM-dd},{r.DaysRequested},{r.Status},{r.Reason.Replace(",", " ")},{r.ApprovedBy},{r.CreatedAt:yyyy-MM-dd}");
            return Encoding.UTF8.GetBytes(sb.ToString());
        }
    }

}
