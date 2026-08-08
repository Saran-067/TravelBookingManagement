import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TravelService } from '../../core/services/travel.service';
import { Payment } from '../../core/models/models';
import { StatusBadgeComponent } from '../../shared/components/status-badge.component';

@Component({
  selector: 'app-my-payments',
  standalone: true,
  imports: [CommonModule, StatusBadgeComponent],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1 class="page-title">Payment History</h1>
        <p class="page-subtitle">View all transaction receipts and payment status for your bookings</p>
      </div>

      @if (isLoading()) {
        <div class="loading-box">Loading payment records...</div>
      } @else if (payments().length === 0) {
        <div class="glass-card empty-card">
          <div class="empty-icon">💳</div>
          <h3>No Payments Found</h3>
          <p>You haven't made any payment transactions yet.</p>
        </div>
      } @else {
        <div class="table-wrapper glass-card">
          <table class="custom-table">
            <thead>
              <tr>
                <th>Payment ID</th>
                <th>Booking ID</th>
                <th>Method</th>
                <th>Txn Reference</th>
                <th>Amount</th>
                <th>Payment Date</th>
                <th>Status</th>
              </tr>
            </thead>
            <tbody>
              @for (pay of payments(); track pay.paymentId) {
                <tr>
                  <td>#{{ pay.paymentId }}</td>
                  <td>#{{ pay.bookingId }}</td>
                  <td><span class="method-tag">{{ pay.paymentMethod }}</span></td>
                  <td><code class="txn-code">{{ pay.transactionId }}</code></td>
                  <td><span class="text-primary font-bold">₹{{ pay.amount }}</span></td>
                  <td>{{ pay.paymentDate | date:'medium' }}</td>
                  <td><app-status-badge [status]="pay.paymentStatus"></app-status-badge></td>
                </tr>
              }
            </tbody>
          </table>
        </div>
      }
    </div>
  `,
  styles: [`
    .method-tag {
      background: rgba(255, 255, 255, 0.08);
      padding: 0.25rem 0.6rem;
      border-radius: 6px;
      font-size: 0.8rem;
      font-weight: 600;
    }
    .txn-code {
      color: #60a5fa;
      font-family: monospace;
      font-size: 0.85rem;
    }
    .text-primary { color: var(--primary); }
    .font-bold { font-weight: 700; }
    .loading-box, .empty-card { text-align: center; padding: 4rem; color: var(--text-muted); }
    .empty-icon { font-size: 3rem; margin-bottom: 1rem; }
  `]
})
export class MyPaymentsComponent implements OnInit {
  private travelService = inject(TravelService);

  payments = signal<Payment[]>([]);
  isLoading = signal(true);

  ngOnInit() {
    this.travelService.getMyPayments().subscribe({
      next: (res) => {
        this.payments.set(res);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }
}
