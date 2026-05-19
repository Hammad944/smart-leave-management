namespace HRLeaves.DTOs
{
    public record LeaveTypeDto(
        int Id,
        string Name,
        string Description,
        int DefaultDays,
        bool IsAccrued,
        decimal AccrualRatePerMonth,
        bool IsActive
    );

    public record CreateLeaveTypeDto(
        string Name,
        string Description,
        int DefaultDays,
        bool IsAccrued,
        decimal AccrualRatePerMonth
    );

    public record UpdateLeaveTypeDto(
        string Name,
        string Description,
        int DefaultDays,
        bool IsAccrued,
        decimal AccrualRatePerMonth,
        bool IsActive
    );

    public record EmployeeDto(
        int Id,
        string Name,
        string Email,
        string Department,
        DateTime HireDate
    );

    public record CreateEmployeeDto(
        string Name,
        string Email,
        string Department,
        DateTime HireDate
    );

    public record LeaveBalanceDto(
        int Id,
        int EmployeeId,
        string EmployeeName,
        int LeaveTypeId,
        string LeaveTypeName,
        decimal TotalDays,
        decimal UsedDays,
        decimal PendingDays,
        decimal RemainingDays,
        int Year
    );

    public record LeaveRequestDto(
        int Id,
        int EmployeeId,
        string EmployeeName,
        int LeaveTypeId,
        string LeaveTypeName,
        DateTime StartDate,
        DateTime EndDate,
        int DaysRequested,
        string Reason,
        string Status,
        string? RejectionComment,
        string? ApprovedBy,
        DateTime CreatedAt
    );

    public record CreateLeaveRequestDto(
        int EmployeeId,
        int LeaveTypeId,
        DateTime StartDate,
        DateTime EndDate,
        string Reason
    );

    public record ApproveRejectDto(
        bool Approve,
        string? RejectionComment,
        string ApprovedBy = "HR Manager"
    );

    public record BulkApproveRejectDto(
        List<int> RequestIds,
        bool Approve,
        string? RejectionComment,
        string ApprovedBy = "HR Manager"
    );

    public record LeaveSettlementDto(
        int Id,
        int EmployeeId,
        string EmployeeName,
        int LeaveTypeId,
        string LeaveTypeName,
        int Year,
        decimal AdjustmentDays,
        string Note,
        DateTime SettledAt,
        string SettledBy
    );

    public record CreateLeaveSettlementDto(
        int EmployeeId,
        int LeaveTypeId,
        int Year,
        decimal AdjustmentDays,
        string Note,
        string SettledBy = "HR Manager"
    );

    public record DashboardSummaryDto(
        int EmployeeId,
        string EmployeeName,
        List<LeaveBalanceDto> Balances,
        List<LeaveRequestDto> RecentRequests
    );

    public record LeaveRequestFilterDto(
        int? EmployeeId,
        int? LeaveTypeId,
        string? Status,
        DateTime? StartDate,
        DateTime? EndDate,
        string? SortBy,
        string? SortDirection
    );

    public record ApiResponse<T>(bool Success, string? Message, T? Data);
}
