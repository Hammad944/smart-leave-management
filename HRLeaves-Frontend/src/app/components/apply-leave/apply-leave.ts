import { Component, OnInit, OnDestroy, inject } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule, AbstractControl } from '@angular/forms';
import { Subject, debounceTime, takeUntil } from 'rxjs';
import { LeaveApiService } from '../../services/api.service';
import { DraftService } from '../../services/draft-service';
import { ToastService } from '../../services/toast-service';
import { Employee, LeaveBalance, LeaveType } from '../../interface/models/models';

@Component({
  selector: 'app-apply-leave',
  standalone: true,
  imports: [ReactiveFormsModule],
  templateUrl: './apply-leave.html',
  styleUrls: ['./apply-leave.css']
})
export class ApplyLeaveComponent implements OnInit, OnDestroy {
  private api = inject(LeaveApiService);
  private toast = inject(ToastService);
  private draftSvc = inject(DraftService);
  private fb = inject(FormBuilder);
  private destroy$ = new Subject<void>();

  employees: Employee[] = [];
  leaveTypes: LeaveType[] = [];
  balances: LeaveBalance[] = [];
  selectedBalance: LeaveBalance | null = null;

  calculatedDays: number | null = null;
  insufficientBalance = false;
  submitting = false;
  draftSaved = false;

  form!: FormGroup;

  ngOnInit(): void {
    this.form = this.fb.group({
      employeeId: ['', Validators.required],
      leaveTypeId: ['', Validators.required],
      startDate: ['', Validators.required],
      endDate: ['', Validators.required],
      reason: ['', [Validators.required, Validators.minLength(10)]]
    }, { validators: this.dateRangeValidator });

    // Load draft
    const draft = this.draftSvc.loadDraft();
    if (draft) { this.form.patchValue(draft); this.draftSaved = true; }

    // Auto-save draft with debounce
    this.form.valueChanges.pipe(debounceTime(800), takeUntil(this.destroy$))
      .subscribe(v => { this.draftSvc.saveDraft(v); this.draftSaved = true; });

    this.api.getEmployees().subscribe(e => this.employees = e);
    this.api.getLeaveTypes().subscribe(lt => this.leaveTypes = lt);
  }

  ngOnDestroy(): void { this.destroy$.next(); this.destroy$.complete(); }

  dateRangeValidator(group: AbstractControl) {
    const start = group.get('startDate')?.value;
    const end = group.get('endDate')?.value;
    if (start && end && new Date(start) > new Date(end))
      return { dateRange: true };
    return null;
  }

  onEmployeeChange(): void {
    const empId = +this.form.value.employeeId;
    if (!empId) return;
    this.api.getBalancesByEmployee(empId, new Date().getFullYear())
      .subscribe(b => { this.balances = b; this.onLeaveTypeChange(); });
  }

  onLeaveTypeChange(): void {
    const ltId = +this.form.value.leaveTypeId;
    this.selectedBalance = this.balances.find(b => b.leaveTypeId === ltId) ?? null;
    this.calcDays();
  }

  calcDays(): void {
    const { startDate, endDate } = this.form.value;
    if (!startDate || !endDate || new Date(startDate) > new Date(endDate)) {
      this.calculatedDays = null; this.insufficientBalance = false; return;
    }
    let days = 0;
    const s = new Date(startDate), e = new Date(endDate);
    for (let d = new Date(s); d <= e; d.setDate(d.getDate() + 1)) {
      if (d.getDay() !== 0 && d.getDay() !== 6) days++;
    }
    this.calculatedDays = days;
    this.insufficientBalance = !!(this.selectedBalance && this.selectedBalance.remainingDays < days);
  }

  isInvalid(field: string): boolean {
    const c = this.form.get(field);
    return !!(c?.invalid && c.touched);
  }

  submit(): void {
    if (this.form.invalid || this.insufficientBalance) { this.form.markAllAsTouched(); return; }
    this.submitting = true;
    const { employeeId, leaveTypeId, startDate, endDate, reason } = this.form.value;
    this.api.createLeaveRequest({ employeeId: +employeeId, leaveTypeId: +leaveTypeId, startDate, endDate, reason })
      .subscribe({
        next: res => {
          this.submitting = false;
          if (res.success) {
            this.toast.show('success', 'Leave request submitted successfully!');
            this.draftSvc.clearDraft();
            this.draftSaved = false;
            this.form.reset();
            this.selectedBalance = null;
            this.calculatedDays = null;
          } else {
            this.toast.show('error', res.message ?? 'Submission failed.');
          }
        },
        error: err => {
          this.submitting = false;
          this.toast.show('error', err?.error?.message ?? 'Submission failed.');
        }
      });
  }

  clearDraft(): void {
    this.draftSvc.clearDraft();
    this.draftSaved = false;
    this.form.reset();
    this.selectedBalance = null;
    this.calculatedDays = null;
    this.toast.show('info', 'Draft cleared.');
  }
}