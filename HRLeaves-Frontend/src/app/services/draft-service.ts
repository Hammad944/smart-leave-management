import { Injectable } from "@angular/core";
import { CreateLeaveRequest } from "../interface/models/models";

@Injectable({ providedIn: 'root' })
export class DraftService {
  private readonly KEY = 'hr_leave_draft';

  saveDraft(draft: Partial<CreateLeaveRequest>): void {
    localStorage.setItem(this.KEY, JSON.stringify(draft));
  }

  loadDraft(): Partial<CreateLeaveRequest> | null {
    const raw = localStorage.getItem(this.KEY);
    return raw ? JSON.parse(raw) : null;
  }

  clearDraft(): void {
    localStorage.removeItem(this.KEY);
  }
}