import { Injectable } from "@angular/core";

// ── Toast Notification Service ────────────────────────────────────────────────
export interface Toast {
  id: number;
  type: 'success' | 'error' | 'warning' | 'info';
  message: string;
}

@Injectable({ providedIn: 'root' })
export class ToastService {
  toasts: Toast[] = [];
  private counter = 0;

  show(type: Toast['type'], message: string): void {
    const id = ++this.counter;
    this.toasts.push({ id, type, message });
    setTimeout(() => this.remove(id), 4000);
  }

  remove(id: number): void {
    this.toasts = this.toasts.filter(t => t.id !== id);
  }
}