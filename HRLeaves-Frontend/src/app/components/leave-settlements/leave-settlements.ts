import { Component, OnInit, inject } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { LeaveApiService } from '../../services/api.service';
import { ToastService } from '../../services/toast-service';
import { Employee, LeaveSettlement, LeaveType } from '../../interface/models/models';

@Component({
  selector: 'app-leave-settlements',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './leave-settlements.html',
  styleUrls: ['./leave-settlements.css']
})
export class LeaveSettlementsComponent implements OnInit {
  private api = inject(LeaveApiService);
  private toast = inject(ToastService);
  private fb = inject(FormBuilder);

  settlements: LeaveSettlement[] = [];
  employees: Employee[] = [];
  leaveTypes: LeaveType[] = [];
  showForm = false;
  form!: FormGroup;

  ngOnInit(): void {
    this.form = this.fb.group({
      employeeId: ['', Validators.required],
      leaveTypeId: ['', Validators.required],
      year: [new Date().getFullYear(), Validators.required],
      adjustmentDays: [null, Validators.required],
      note: ['', Validators.required],
      settledBy: ['HR Manager']
    });
    this.api.getEmployees().subscribe(e => this.employees = e);
    this.api.getLeaveTypes().subscribe(lt => this.leaveTypes = lt);
    this.load();
  }

  load(): void {
    this.api.getSettlements().subscribe(s => this.settlements = s);
  }

  isInvalid(f: string): boolean { const c = this.form.get(f); return !!(c?.invalid && c.touched); }

  save(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    const v = this.form.value;
    this.api.createSettlement({ ...v, employeeId: +v.employeeId, leaveTypeId: +v.leaveTypeId }).subscribe({
      next: () => { this.toast.show('success', 'Settlement recorded.'); this.showForm = false; this.form.reset({ year: new Date().getFullYear(), settledBy: 'HR Manager' }); this.load(); },
      error: () => this.toast.show('error', 'Failed to save settlement.')
    });
  }
}