import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TravelService } from '../../core/services/travel.service';
import { Cancellation } from '../../core/models/models';
import { StatusBadgeComponent } from '../../shared/components/status-badge.component';

@Component({
  selector: 'app-my-cancellations',
  standalone: true,
  imports: [CommonModule, StatusBadgeComponent],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1 class="page-title">My Cancellations & Refunds</h1>
        <p class="page-subtitle">Track ticket cancellation requests, refund statuses and transaction IDs</p>
      </div>

      @if (isLoading()) {
        <div class="loading-box">Loading cancellation history...</div>
      } @else if (cancellations().length === 0) {
        <div class="glass-card empty-card">
          <div class="empty-icon">↩️</div>
          <h3>No Cancellations</h3>
          <p>You haven't requested any ticket cancellations.</p>
        </div>
      } @else {
        <div class="cancellations-grid">
          @for (item of cancellations(); track item.cancellationId) {
            <div class="glass-card cancel-card">
              <div class="card-header">
                <div>
                  <span class="cancel-id">Cancellation #{{ item.cancellationId }}</span>
                  <span class="booking-link">Booking #{{ item.bookingId }}</span>
                </div>
                <app-status-badge [status]="item.status"></app-status-badge>
              </div>

              <div class="card-body">
                <div class="info-row">
                  <span class="lbl">Reason:</span>
                  <span class="val">{{ item.cancelReason }}</span>
                </div>
                <div class="info-row">
                  <span class="lbl">Requested Date:</span>
                  <span class="val">{{ item.cancellationDate | date:'medium' }}</span>
                </div>
                @if (item.refundAmount !== null) {
                  <div class="info-row highlight">
                    <span class="lbl">Refund Amount:</span>
                    <span class="val text-primary font-bold">₹{{ item.refundAmount }}</span>
                  </div>
                }
                @if (item.refundMethod) {
                  <div class="info-row">
                    <span class="lbl">Refund Method:</span>
                    <span class="val">{{ item.refundMethod }}</span>
                  </div>
                }
              </div>
            </div>
          }
        </div>
      }
    </div>
  `,
  styles: [`
    .cancellations-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(320px, 1fr));
      gap: 1.5rem;
    }
    .card-header {
      display: flex;
      justify-content: space-between;
      align-items: flex-start;
      margin-bottom: 1rem;
      padding-bottom: 0.8rem;
      border-bottom: 1px solid var(--border-color);
    }
    .cancel-id { display: block; font-weight: 800; font-size: 1.1rem; color: #fff; }
    .booking-link { font-size: 0.8rem; color: var(--secondary); font-weight: 600; }
    .info-row { display: flex; justify-content: space-between; font-size: 0.88rem; margin-bottom: 0.5rem; }
    .lbl { color: var(--text-muted); }
    .val { font-weight: 600; text-align: right; }
    .highlight { background: rgba(16, 185, 129, 0.1); padding: 0.6rem; border-radius: 8px; }
    .text-primary { color: var(--primary); }
    .font-bold { font-weight: 800; }
    .loading-box, .empty-card { text-align: center; padding: 4rem; color: var(--text-muted); }
    .empty-icon { font-size: 3rem; margin-bottom: 1rem; }
  `]
})
export class MyCancellationsComponent implements OnInit {
  private travelService = inject(TravelService);

  cancellations = signal<Cancellation[]>([]);
  isLoading = signal(true);

  ngOnInit() {
    this.travelService.getMyCancellations().subscribe({
      next: (res) => {
        this.cancellations.set(res);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }
}
