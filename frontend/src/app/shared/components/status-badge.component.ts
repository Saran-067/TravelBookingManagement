import { Component, Input } from '@angular/core';
import { CommonModule } from '@angular/common';

@Component({
  selector: 'app-status-badge',
  standalone: true,
  imports: [CommonModule],
  template: `
    <span class="badge" [ngClass]="badgeClass">
      <span class="badge-dot"></span>
      {{ status }}
    </span>
  `,
  styles: [`
    .badge {
      display: inline-flex;
      align-items: center;
      gap: 6px;
      padding: 4px 10px;
      border-radius: 9999px;
      font-size: 0.78rem;
      font-weight: 600;
      letter-spacing: 0.02em;
      text-transform: capitalize;
    }
    .badge-dot {
      width: 6px;
      height: 6px;
      border-radius: 50%;
    }

    /* Colors */
    .success, .confirmed, .available, .booked, .refunded {
      background: rgba(16, 185, 129, 0.12);
      color: #10b981;
      border: 1px solid rgba(16, 185, 129, 0.3);
    }
    .success .badge-dot, .confirmed .badge-dot, .available .badge-dot, .booked .badge-dot, .refunded .badge-dot {
      background-color: #10b981;
    }

    .warning, .pending, .paymentpending, .requested, .reserved {
      background: rgba(245, 158, 11, 0.12);
      color: #f59e0b;
      border: 1px solid rgba(245, 158, 11, 0.3);
    }
    .warning .badge-dot, .pending .badge-dot, .paymentpending .badge-dot, .requested .badge-dot, .reserved .badge-dot {
      background-color: #f59e0b;
    }

    .danger, .failed, .cancelled, .rejected, .blocked, .unavailable, .paymentfailed {
      background: rgba(239, 68, 68, 0.12);
      color: #ef4444;
      border: 1px solid rgba(239, 68, 68, 0.3);
    }
    .danger .badge-dot, .failed .badge-dot, .cancelled .badge-dot, .rejected .badge-dot, .blocked .badge-dot, .unavailable .badge-dot, .paymentfailed .badge-dot {
      background-color: #ef4444;
    }

    .info, .scheduled, .active {
      background: rgba(59, 130, 246, 0.12);
      color: #3b82f6;
      border: 1px solid rgba(59, 130, 246, 0.3);
    }
    .info .badge-dot, .scheduled .badge-dot, .active .badge-dot {
      background-color: #3b82f6;
    }
  `]
})
export class StatusBadgeComponent {
  @Input() status: string = '';

  get badgeClass(): string {
    return (this.status || '').toLowerCase().replace(/\s+/g, '');
  }
}
