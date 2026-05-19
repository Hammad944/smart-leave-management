import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { LeaveApiService } from '../../services/api.service';
import { ToastService } from '../../services/toast-service';
import { DashboardSummary, Employee, LeaveRequest } from '../../interface/models/models';

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [FormsModule,CommonModule],
  templateUrl: './dashboard.html',
  styleUrls: ['./dashboard.css']
})
export class DashboardComponent implements OnInit {
  private api = inject(LeaveApiService);
  private toast = inject(ToastService);

  employees: Employee[] = [];
  dashboard: DashboardSummary | null = null;
  selectedEmployeeId = 1;
  loading = false;
  currentYear = new Date().getFullYear();

  ngOnInit(): void {
    this.api.getEmployees().subscribe(emps => {
      this.employees = emps;
      if (emps.length) {
        this.selectedEmployeeId = emps[0].id;
        this.loadDashboard();
      }
    });
  }

  loadDashboard(): void {
    this.loading = true;
    this.api.getDashboard(this.selectedEmployeeId).subscribe({
      next: d => { this.dashboard = d; this.loading = false; },
      error: () => { this.toast.show('error', 'Failed to load dashboard.'); this.loading = false; }
    });
  }

  getUsedPct(b: any): number {
    if (!b.totalDays) return 0;
    return Math.min(100, ((b.usedDays + b.pendingDays) / b.totalDays) * 100);
  }

  getStatusClass(b: any): string {
    const pct = this.getUsedPct(b);
    if (pct >= 80) return 'danger';
    if (pct >= 60) return 'warn';
    return '';
  }

  cancel(r: LeaveRequest): void {
    this.api.cancelRequest(r.id).subscribe({
      next: res => {
        if (res.success) { this.toast.show('success', 'Request cancelled.'); this.loadDashboard(); }
        else this.toast.show('error', res.message ?? 'Failed to cancel.');
      },
      error: () => this.toast.show('error', 'Failed to cancel request.')
    });
  }

  exportCsv(): void {
    window.open(this.api.getExportUrl({ employeeId: this.selectedEmployeeId }), '_blank');
  }
}