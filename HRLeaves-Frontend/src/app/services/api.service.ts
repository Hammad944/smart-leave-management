import { Injectable, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable, map } from 'rxjs';
import {
  ApiResponse, Employee, LeaveType, LeaveBalance, LeaveRequest,
  CreateLeaveRequest, ApproveRejectDto, BulkApproveRejectDto,
  LeaveSettlement, CreateLeaveSettlement, DashboardSummary, LeaveRequestFilter
} from '../interface/models/models';

const BASE_URL = 'http://localhost:5043/api';

@Injectable({ providedIn: 'root' })
export class LeaveApiService {
  private http = inject(HttpClient);

  // ── Employees ────────────────────────────────────────────────────────────
  getEmployees(): Observable<Employee[]> {
    return this.http.get<ApiResponse<Employee[]>>(`${BASE_URL}/employees`)
      .pipe(map(r => r.data));
  }

  getEmployee(id: number): Observable<Employee> {
    return this.http.get<ApiResponse<Employee>>(`${BASE_URL}/employees/${id}`)
      .pipe(map(r => r.data));
  }

  getDashboard(employeeId: number): Observable<DashboardSummary> {
    return this.http.get<ApiResponse<DashboardSummary>>(`${BASE_URL}/employees/${employeeId}/dashboard`)
      .pipe(map(r => r.data));
  }

  createEmployee(emp: Partial<Employee>): Observable<Employee> {
    return this.http.post<ApiResponse<Employee>>(`${BASE_URL}/employees`, emp)
      .pipe(map(r => r.data));
  }

  // ── Leave Types ──────────────────────────────────────────────────────────
  getLeaveTypes(): Observable<LeaveType[]> {
    return this.http.get<ApiResponse<LeaveType[]>>(`${BASE_URL}/leavetypes`)
      .pipe(map(r => r.data));
  }

  createLeaveType(lt: Partial<LeaveType>): Observable<LeaveType> {
    return this.http.post<ApiResponse<LeaveType>>(`${BASE_URL}/leavetypes`, lt)
      .pipe(map(r => r.data));
  }

  updateLeaveType(id: number, lt: Partial<LeaveType>): Observable<LeaveType> {
    return this.http.put<ApiResponse<LeaveType>>(`${BASE_URL}/leavetypes/${id}`, lt)
      .pipe(map(r => r.data));
  }

  deleteLeaveType(id: number): Observable<void> {
    return this.http.delete<void>(`${BASE_URL}/leavetypes/${id}`);
  }

  // ── Leave Balances ────────────────────────────────────────────────────────
  getBalancesByEmployee(employeeId: number, year?: number): Observable<LeaveBalance[]> {
    let params = new HttpParams();
    if (year) params = params.set('year', year.toString());
    return this.http.get<ApiResponse<LeaveBalance[]>>(`${BASE_URL}/leavebalances/employee/${employeeId}`, { params })
      .pipe(map(r => r.data));
  }

  // ── Leave Requests ────────────────────────────────────────────────────────
  getLeaveRequests(filter: LeaveRequestFilter = {}): Observable<LeaveRequest[]> {
    let params = new HttpParams();
    Object.entries(filter).forEach(([k, v]) => {
      if (v !== undefined && v !== null && v !== '') params = params.set(k, String(v));
    });
    return this.http.get<ApiResponse<LeaveRequest[]>>(`${BASE_URL}/leaverequests`, { params })
      .pipe(map(r => r.data));
  }

  createLeaveRequest(req: CreateLeaveRequest): Observable<ApiResponse<LeaveRequest>> {
    return this.http.post<ApiResponse<LeaveRequest>>(`${BASE_URL}/leaverequests`, req);
  }

  approveReject(id: number, dto: ApproveRejectDto): Observable<ApiResponse<LeaveRequest>> {
    return this.http.patch<ApiResponse<LeaveRequest>>(`${BASE_URL}/leaverequests/${id}/status`, dto);
  }

  bulkApproveReject(dto: BulkApproveRejectDto): Observable<ApiResponse<LeaveRequest[]>> {
    return this.http.patch<ApiResponse<LeaveRequest[]>>(`${BASE_URL}/leaverequests/bulk-status`, dto);
  }

  cancelRequest(id: number): Observable<ApiResponse<null>> {
    return this.http.patch<ApiResponse<null>>(`${BASE_URL}/leaverequests/${id}/cancel`, {});
  }

  getExportUrl(filter: LeaveRequestFilter = {}): string {
    const params = new URLSearchParams();
    Object.entries(filter).forEach(([k, v]) => {
      if (v !== undefined && v !== null && v !== '') params.set(k, String(v));
    });
    return `${BASE_URL}/leaverequests/export?${params.toString()}`;
  }

  // ── Settlements ───────────────────────────────────────────────────────────
  getSettlements(employeeId?: number): Observable<LeaveSettlement[]> {
    let params = new HttpParams();
    if (employeeId) params = params.set('employeeId', employeeId.toString());
    return this.http.get<ApiResponse<LeaveSettlement[]>>(`${BASE_URL}/leavesettlements`, { params })
      .pipe(map(r => r.data));
  }

  createSettlement(s: CreateLeaveSettlement): Observable<LeaveSettlement> {
    return this.http.post<ApiResponse<LeaveSettlement>>(`${BASE_URL}/leavesettlements`, s)
      .pipe(map(r => r.data));
  }
}

