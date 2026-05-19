namespace HRLeaves.Models
{
    public class Employee
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public DateTime HireDate { get; set; }
        public string Department { get; set; } = string.Empty;

        public ICollection<LeaveBalance> LeaveBalances { get; set; } = [];
        public ICollection<LeaveRequest> LeaveRequests { get; set; } = [];
    }
    public class LeaveType
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public int DefaultDays { get; set; }
        public bool IsAccrued { get; set; }
        public decimal AccrualRatePerMonth { get; set; }  // e.g. 1.25 for Vacation
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public ICollection<LeaveBalance> LeaveBalances { get; set; } = [];
        public ICollection<LeaveRequest> LeaveRequests { get; set; } = [];
    }
    public class LeaveBalance
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public int LeaveTypeId { get; set; }
        public decimal TotalDays { get; set; }
        public decimal UsedDays { get; set; }
        public decimal PendingDays { get; set; }
        public decimal RemainingDays => TotalDays - UsedDays - PendingDays;
        public int Year { get; set; }
        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;

        public Employee Employee { get; set; } = null!;
        public LeaveType LeaveType { get; set; } = null!;
    }
    public class LeaveRequest
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public int LeaveTypeId { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        public int DaysRequested { get; set; }
        public string Reason { get; set; } = string.Empty;
        public LeaveStatus Status { get; set; } = LeaveStatus.Pending;
        public string? RejectionComment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
        public string? ApprovedBy { get; set; }

        public Employee Employee { get; set; } = null!;
        public LeaveType LeaveType { get; set; } = null!;
    }
    public class LeaveSettlement
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public int LeaveTypeId { get; set; }
        public int Year { get; set; }
        public decimal AdjustmentDays { get; set; }
        public string Note { get; set; } = string.Empty;
        public DateTime SettledAt { get; set; } = DateTime.UtcNow;
        public string SettledBy { get; set; } = "HR";

        public Employee Employee { get; set; } = null!;
        public LeaveType LeaveType { get; set; } = null!;
    }
    public enum LeaveStatus
    {
        Pending = 0,
        Approved = 1,
        Rejected = 2,
        Cancelled = 3
    }
}
