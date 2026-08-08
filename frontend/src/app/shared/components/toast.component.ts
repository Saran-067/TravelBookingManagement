import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-toast',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="toast-container">
      @for (toast of toastService.toasts(); track toast.id) {
        <div class="toast-item" [ngClass]="toast.type">
          <div class="toast-icon">
            @if (toast.type === 'success') { ✓ }
            @else if (toast.type === 'error') { ✕ }
            @else if (toast.type === 'warning') { ⚠ }
            @else { ℹ }
          </div>
          <div class="toast-text">{{ toast.text }}</div>
          <button class="toast-close" (click)="toastService.remove(toast.id)">×</button>
        </div>
      }
    </div>
  `,
  styles: [`
    .toast-container {
      position: fixed;
      top: 20px;
      right: 20px;
      z-index: 9999;
      display: flex;
      flex-direction: column;
      gap: 10px;
      max-width: 380px;
      width: 100%;
      pointer-events: none;
    }
    .toast-item {
      pointer-events: auto;
      display: flex;
      align-items: center;
      padding: 12px 16px;
      border-radius: 12px;
      box-shadow: 0 10px 25px -5px rgba(0, 0, 0, 0.3);
      backdrop-filter: blur(10px);
      color: #fff;
      font-size: 0.9rem;
      font-weight: 500;
      animation: slideIn 0.3s cubic-bezier(0.16, 1, 0.3, 1);
    }
    @keyframes slideIn {
      from { transform: translateX(100%); opacity: 0; }
      to { transform: translateX(0); opacity: 1; }
    }
    .toast-item.success { background: rgba(16, 185, 129, 0.92); border: 1px solid rgba(52, 211, 153, 0.4); }
    .toast-item.error { background: rgba(239, 68, 68, 0.92); border: 1px solid rgba(248, 113, 113, 0.4); }
    .toast-item.warning { background: rgba(245, 158, 11, 0.92); border: 1px solid rgba(251, 191, 36, 0.4); }
    .toast-item.info { background: rgba(59, 130, 246, 0.92); border: 1px solid rgba(96, 165, 250, 0.4); }
    .toast-icon {
      font-weight: bold;
      margin-right: 10px;
      font-size: 1.1rem;
    }
    .toast-text {
      flex: 1;
    }
    .toast-close {
      background: none;
      border: none;
      color: #fff;
      font-size: 1.3rem;
      cursor: pointer;
      opacity: 0.8;
      padding: 0 0 0 10px;
    }
    .toast-close:hover { opacity: 1; }
  `]
})
export class ToastComponent {
  toastService = inject(ToastService);
}
