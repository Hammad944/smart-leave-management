export interface ApiResponse<T> {
  success: boolean;
  message: string | null;
  data: T;
}

export interface Employee {
  id: number;
  name: string;
  email: string;
  department: string;
  hireDate: string;
}

export interface LeaveType {
  id: number;
  name: string;
  description: string;
  defaultDays: number;
  isAccrued: boolean;
  accrualRatePerMonth: number;
  isActive: boolean;
}

export interface LeaveBalance {
  id: number;
  employeeId: number;
  employeeName: string;
  leaveTypeId: number;
  leaveTypeName: string;
  totalDays: number;
  usedDays: number;
  pendingDays: number;
  remainingDays: number;
  year: number;
}

export type LeaveStatus = 'Pending' | 'Approved' | 'Rejected' | 'Cancelled';

export interface LeaveRequest {
  id: number;
  employeeId: number;
  employeeName: string;
  leaveTypeId: number;
  leaveTypeName: string;
  startDate: string;
  endDate: string;
  daysRequested: number;
  reason: string;
  status: LeaveStatus;
  rejectionComment: string | null;
  approvedBy: string | null;
  createdAt: string;
}

export interface CreateLeaveRequest {
  employeeId: number;
  leaveTypeId: number;
  startDate: string;
  endDate: string;
  reason: string;
}

export interface ApproveRejectDto {
  approve: boolean;
  rejectionComment?: string;
  approvedBy?: string;
}

export interface BulkApproveRejectDto {
  requestIds: number[];
  approve: boolean;
  rejectionComment?: string;
  approvedBy?: string;
}

export interface LeaveSettlement {
  id: number;
  employeeId: number;
  employeeName: string;
  leaveTypeId: number;
  leaveTypeName: string;
  year: number;
  adjustmentDays: number;
  note: string;
  settledAt: string;
  settledBy: string;
}

export interface CreateLeaveSettlement {
  employeeId: number;
  leaveTypeId: number;
  year: number;
  adjustmentDays: number;
  note: string;
  settledBy?: string;
}

export interface DashboardSummary {
  employeeId: number;
  employeeName: string;
  balances: LeaveBalance[];
  recentRequests: LeaveRequest[];
}

export interface LeaveRequestFilter {
  employeeId?: number;
  leaveTypeId?: number;
  status?: string;
  startDate?: string;
  endDate?: string;
  sortBy?: string;
  sortDirection?: string;
}