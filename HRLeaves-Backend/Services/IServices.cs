using HRLeaves.DTOs;

namespace HRLeaves.Services
{
    // ── Interfaces ───────────────────────────────────────────────────────────────
    public interface ILeaveTypeService
    {
        Task<IEnumerable<LeaveTypeDto>> GetAllAsync();
        Task<LeaveTypeDto?> GetByIdAsync(int id);
        Task<LeaveTypeDto> CreateAsync(CreateLeaveTypeDto dto);
        Task<LeaveTypeDto?> UpdateAsync(int id, UpdateLeaveTypeDto dto);
        Task<bool> DeleteAsync(int id);
    }
    public interface ILeaveRequestService
    {
        Task<IEnumerable<LeaveRequestDto>> GetAllAsync(LeaveRequestFilterDto filter);
        Task<LeaveRequestDto?> GetByIdAsync(int id);
        Task<(LeaveRequestDto? request, string? error)> CreateAsync(CreateLeaveRequestDto dto);
        Task<(LeaveRequestDto? request, string? error)> ApproveRejectAsync(int id, ApproveRejectDto dto);
        Task<(List<LeaveRequestDto> results, string? error)> BulkApproveRejectAsync(BulkApproveRejectDto dto);
        Task<bool> CancelAsync(int id);
        Task<byte[]> ExportToCsvAsync(LeaveRequestFilterDto filter);
    }
    public interface ILeaveBalanceService
    {
        Task<IEnumerable<LeaveBalanceDto>> GetByEmployeeAsync(int employeeId, int? year = null);
        Task<IEnumerable<LeaveBalanceDto>> GetAllAsync(int? year = null);
    }

    public interface ILeaveSettlementService
    {
        Task<IEnumerable<LeaveSettlementDto>> GetAllAsync(int? employeeId = null);
        Task<LeaveSettlementDto> CreateAsync(CreateLeaveSettlementDto dto);
    }

    public interface IEmployeeService
    {
        Task<IEnumerable<EmployeeDto>> GetAllAsync();
        Task<EmployeeDto?> GetByIdAsync(int id);
        Task<EmployeeDto> CreateAsync(CreateEmployeeDto dto);
        Task<DashboardSummaryDto?> GetDashboardAsync(int employeeId);
    }
}
