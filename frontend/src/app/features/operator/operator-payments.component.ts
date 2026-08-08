import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TravelService } from '../../core/services/travel.service';
import { Payment } from '../../core/models/models';
import { StatusBadgeComponent } from '../../shared/components/status-badge.component';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-operator-payments',
  standalone: true,
  imports: [CommonModule, StatusBadgeComponent],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1 class="page-title">Operator Payment Approvals</h1>
        <p class="page-subtitle">Verify passenger payments and confirm seat reservations</p>
      </div>

      @if (isLoading()) {
        <div class="loading-box">Loading payment records...</div>
      } @else if (payments().length === 0) {
        <div class="glass-card empty-card">
          <div class="empty-icon">💰</div>
          <h3>No Payments Pending</h3>
          <p>There are no customer payment transactions to review right now.</p>
        </div>
      } @else {
        <div class="table-wrapper glass-card">
          <table class="custom-table">
            <thead>
              <tr>
                <th>Payment ID</th>
                <th>Booking ID</th>
                <th>Method</th>
                <th>Transaction UTR</th>
                <th>Amount</th>
                <th>Date</th>
                <th>Status</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              @for (pay of payments(); track pay.paymentId) {
                <tr>
                  <td>#{{ pay.paymentId }}</td>
                  <td>#{{ pay.bookingId }}</td>
                  <td><span class="method-tag">{{ pay.paymentMethod }}</span></td>
                  <td><code>{{ pay.transactionId }}</code></td>
                  <td><span class="text-primary font-bold">₹{{ pay.amount }}</span></td>
                  <td>{{ pay.paymentDate | date:'short' }}</td>
                  <td><app-status-badge [status]="pay.paymentStatus"></app-status-badge></td>
                  <td>
                    @if (pay.paymentStatus === 'Pending') {
                      <div class="action-btns">
                        <button (click)="updateStatus(pay, 'Success')" class="btn btn-primary btn-sm">
                          ✓ Approve
                        </button>
                        <button (click)="updateStatus(pay, 'Failed')" class="btn btn-danger btn-sm">
                          ✕ Reject
                        </button>
                      </div>
                    } @else {
                      <span class="text-muted">Processed</span>
                    }
                  </td>
                </tr>
              }
            </tbody>
          </table>
        </div>
      }
    </div>
  `,
  styles: [`
    .method-tag { background: rgba(255, 255, 255, 0.08); padding: 0.25rem 0.6rem; border-radius: 6px; font-size: 0.8rem; font-weight: 600; }
    .text-primary { color: var(--primary); }
    .text-muted { color: var(--text-muted); font-size: 0.82rem; }
    .font-bold { font-weight: 700; }
    .action-btns { display: flex; gap: 0.5rem; }
    .loading-box, .empty-card { text-align: center; padding: 4rem; color: var(--text-muted); }
    .empty-icon { font-size: 3rem; margin-bottom: 1rem; }
  `]
})
export class OperatorPaymentsComponent implements OnInit {
  private travelService = inject(TravelService);
  private toastService = inject(ToastService);

  payments = signal<Payment[]>([]);
  isLoading = signal(true);

  ngOnInit() {
    this.loadPayments();
  }

  loadPayments() {
    this.isLoading.set(true);
    this.travelService.getOperatorPayments().subscribe({
      next: (res) => {
        this.payments.set(res);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }

  updateStatus(payment: Payment, status: 'Success' | 'Failed') {
    this.travelService
      .updatePaymentStatus(payment.paymentId, {
        paymentStatus: status,
        transactionId: payment.transactionId,
      })
      .subscribe({
        next: () => {
          this.toastService.success(`Payment #${payment.paymentId} set to ${status}.`);
          this.loadPayments();
        },
      });
  }
}
