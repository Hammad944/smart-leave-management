import { Component, OnInit, inject } from '@angular/core';
import { FormBuilder, FormGroup, Validators, ReactiveFormsModule } from '@angular/forms';
import { LeaveApiService } from '../../services/api.service';
import { ToastService } from '../../services/toast-service';
import { LeaveType } from '../../interface/models/models';

@Component({
  selector: 'app-leave-types',
  standalone: true,
  imports: [ ReactiveFormsModule],
  templateUrl: './leave-types.html',
  styleUrls: ['./leave-types.css']
})
export class LeaveTypesComponent implements OnInit {
  private api = inject(LeaveApiService);
  private toast = inject(ToastService);
  private fb = inject(FormBuilder);

  leaveTypes: LeaveType[] = [];
  showForm = false;
  editing: LeaveType | null = null;
  form!: FormGroup;

  ngOnInit(): void { this.load(); }

  load(): void {
    this.api.getLeaveTypes().subscribe(lt => this.leaveTypes = lt);
  }

  initForm(lt?: LeaveType): void {
    this.form = this.fb.group({
      name: [lt?.name ?? '', Validators.required],
      description: [lt?.description ?? ''],
      defaultDays: [lt?.defaultDays ?? 1, [Validators.required, Validators.min(1)]],
      isAccrued: [lt?.isAccrued ?? false],
      accrualRatePerMonth: [lt?.accrualRatePerMonth ?? 0],
      isActive: [lt?.isActive ?? true]
    });
  }

  openCreate(): void { this.editing = null; this.initForm(); this.showForm = true; }
  openEdit(lt: LeaveType): void { this.editing = lt; this.initForm(lt); this.showForm = true; }

  onAccruedChange(): void {
    if (!this.form.value.isAccrued) this.form.patchValue({ accrualRatePerMonth: 0 });
  }

  isInvalid(f: string): boolean { const c = this.form.get(f); return !!(c?.invalid && c.touched); }

  save(): void {
    if (this.form.invalid) { this.form.markAllAsTouched(); return; }
    const v = this.form.value;
    if (this.editing) {
      this.api.updateLeaveType(this.editing.id, v).subscribe({
        next: () => { this.toast.show('success', 'Leave type updated.'); this.showForm = false; this.load(); },
        error: () => this.toast.show('error', 'Update failed.')
      });
    } else {
      this.api.createLeaveType(v).subscribe({
        next: () => { this.toast.show('success', 'Leave type created.'); this.showForm = false; this.load(); },
        error: () => this.toast.show('error', 'Creation failed.')
      });
    }
  }

  delete(lt: LeaveType): void {
    if (!confirm(`Deactivate "${lt.name}"?`)) return;
    this.api.deleteLeaveType(lt.id).subscribe({
      next: () => { this.toast.show('success', 'Leave type deactivated.'); this.load(); },
      error: () => this.toast.show('error', 'Delete failed.')
    });
  }
}