import { Component, OnInit, inject } from '@angular/core';
import { NgFor, NgIf, NgClass, CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { LeaveApiService } from '../../services/api.service';
import { ToastService } from '../../services/toast-service';
import { LeaveRequest, LeaveRequestFilter, LeaveType } from '../../interface/models/models';

@Component({
  selector: 'app-leave-approval',
  standalone: true,
  imports: [FormsModule,CommonModule],
  templateUrl: './leave-approval.html',
  styleUrls: ['./leave-approval.css']
})
export class LeaveApprovalComponent implements OnInit {
  private api = inject(LeaveApiService);
  private toast = inject(ToastService);

  requests: LeaveRequest[] = [];
  leaveTypes: LeaveType[] = [];
  selectedIds: number[] = [];
  rejectingId: number | null = null;
  rejectionComment = '';
  filter: LeaveRequestFilter = { status: 'Pending' };
  sortBy = '';
  sortDir = 'asc';

  get pending(): LeaveRequest[] { return this.requests.filter(r => r.status === 'Pending'); }

  ngOnInit(): void {
    this.api.getLeaveTypes().subscribe(lt => this.leaveTypes = lt);
    this.load();
  }

  load(): void {
    this.api.getLeaveRequests({ ...this.filter, sortBy: this.sortBy, sortDirection: this.sortDir })
      .subscribe({ next: r => this.requests = r, error: () => this.toast.show('error', 'Failed to load requests.') });
  }

  sort(field: string): void {
    if (this.sortBy === field) this.sortDir = this.sortDir === 'asc' ? 'desc' : 'asc';
    else { this.sortBy = field; this.sortDir = 'asc'; }
    this.load();
  }

  sortIcon(field: string): string {
    if (this.sortBy !== field) return '';
    return this.sortDir === 'asc' ? '↑' : '↓';
  }

  resetFilter(): void { this.filter = {}; this.load(); }

  toggleAll(e: Event): void {
    const checked = (e.target as HTMLInputElement).checked;
    this.selectedIds = checked ? this.pending.map(r => r.id) : [];
  }

  toggleSelect(id: number): void {
    if (this.selectedIds.includes(id)) this.selectedIds = this.selectedIds.filter(i => i !== id);
    else this.selectedIds.push(id);
  }

  approve(r: LeaveRequest): void {
    this.api.approveReject(r.id, { approve: true, approvedBy: 'HR Manager' }).subscribe({
      next: res => { if (res.success) { this.toast.show('success', 'Request approved.'); this.load(); } },
      error: () => this.toast.show('error', 'Approval failed.')
    });
  }

  showReject(r: LeaveRequest): void { this.rejectingId = r.id; this.rejectionComment = ''; }

  confirmReject(r: LeaveRequest): void {
    this.api.approveReject(r.id, { approve: false, rejectionComment: this.rejectionComment }).subscribe({
      next: res => { if (res.success) { this.toast.show('success', 'Request rejected.'); this.rejectingId = null; this.load(); } },
      error: () => this.toast.show('error', 'Rejection failed.')
    });
  }

  bulkAction(approve: boolean): void {
    this.api.bulkApproveReject({ requestIds: this.selectedIds, approve, approvedBy: 'HR Manager' }).subscribe({
      next: res => {
        this.toast.show('success', `${res.data?.length ?? 0} requests ${approve ? 'approved' : 'rejected'}.`);
        this.selectedIds = []; this.load();
      },
      error: () => this.toast.show('error', 'Bulk action failed.')
    });
  }
}