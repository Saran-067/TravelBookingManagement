import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TravelService } from '../../core/services/travel.service';
import { Cancellation } from '../../core/models/models';
import { StatusBadgeComponent } from '../../shared/components/status-badge.component';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-operator-cancellations',
  standalone: true,
  imports: [CommonModule, FormsModule, StatusBadgeComponent],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1 class="page-title">Operator Cancellation Requests</h1>
        <p class="page-subtitle">Review passenger refund requests and issue electronic refunds</p>
      </div>

      @if (isLoading()) {
        <div class="loading-box">Loading cancellation requests...</div>
      } @else if (cancellations().length === 0) {
        <div class="glass-card empty-card">
          <div class="empty-icon">↩️</div>
          <h3>No Cancellation Requests</h3>
          <p>There are no pending refund requests for your buses.</p>
        </div>
      } @else {
        <div class="cancellations-grid">
          @for (item of cancellations(); track item.cancellationId) {
            <div class="glass-card cancel-card">
              <div class="card-header">
                <div>
                  <span class="cancel-id">Request #{{ item.cancellationId }}</span>
                  <span class="booking-tag">Booking #{{ item.bookingId }}</span>
                </div>
                <app-status-badge [status]="item.status"></app-status-badge>
              </div>

              <div class="card-body">
                <div class="info-row">
                  <span class="lbl">Reason:</span>
                  <span class="val">{{ item.cancelReason }}</span>
                </div>
                <div class="info-row">
                  <span class="lbl">Date Requested:</span>
                  <span class="val">{{ item.cancellationDate | date:'medium' }}</span>
                </div>
                @if (item.refundAmount !== null) {
                  <div class="info-row highlight">
                    <span class="lbl">Refund Issued:</span>
                    <span class="val text-primary font-bold">₹{{ item.refundAmount }}</span>
                  </div>
                }
              </div>

              @if (item.status === 'Requested') {
                <div class="card-actions">
                  <button (click)="openApproveModal(item)" class="btn btn-primary btn-sm">
                    ✓ Approve Refund
                  </button>
                  <button (click)="openRejectModal(item)" class="btn btn-danger btn-sm">
                    ✕ Reject
                  </button>
                </div>
              }
            </div>
          }
        </div>
      }

      <!-- Approve Modal -->
      @if (showApproveModal()) {
        <div class="modal-overlay">
          <div class="modal-content">
            <div class="modal-header">
              <h3 class="modal-title">Approve Refund for #{{ activeItem()?.cancellationId }}</h3>
              <button (click)="showApproveModal.set(false)" class="close-btn">×</button>
            </div>

            <div class="form-group">
              <label class="form-label">Refund Amount (₹)</label>
              <input type="number" [(ngModel)]="refundAmount" class="form-control" placeholder="2000" />
            </div>

            <div class="form-group">
              <label class="form-label">Refund Method</label>
              <select [(ngModel)]="refundMethod" class="form-control">
                <option value="UPI">UPI Refund</option>
                <option value="Card">Original Payment Method</option>
              </select>
            </div>

            <div class="form-group">
              <label class="form-label">Refund Transaction Reference</label>
              <input type="text" [(ngModel)]="refundTxnId" class="form-control" placeholder="REFUND_TXN_1001" />
            </div>

            <div class="modal-actions">
              <button (click)="showApproveModal.set(false)" class="btn btn-secondary">Cancel</button>
              <button (click)="submitApprove()" [disabled]="!refundAmount || !refundTxnId" class="btn btn-primary">
                Issue Refund
              </button>
            </div>
          </div>
        </div>
      }

      <!-- Reject Modal -->
      @if (showRejectModal()) {
        <div class="modal-overlay">
          <div class="modal-content">
            <div class="modal-header">
              <h3 class="modal-title">Reject Request #{{ activeItem()?.cancellationId }}</h3>
              <button (click)="showRejectModal.set(false)" class="close-btn">×</button>
            </div>

            <div class="form-group">
              <label class="form-label">Rejection Reason</label>
              <input type="text" [(ngModel)]="rejectionReason" class="form-control" placeholder="Cancellation window has expired." />
            </div>

            <div class="modal-actions">
              <button (click)="showRejectModal.set(false)" class="btn btn-secondary">Cancel</button>
              <button (click)="submitReject()" [disabled]="!rejectionReason" class="btn btn-danger">
                Reject Request
              </button>
            </div>
          </div>
        </div>
      }
    </div>
  `,
  styles: [`
    .cancellations-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(320px, 1fr)); gap: 1.5rem; }
    .card-header { display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 1rem; padding-bottom: 0.8rem; border-bottom: 1px solid var(--border-color); }
    .cancel-id { display: block; font-weight: 800; font-size: 1.1rem; color: #fff; }
    .booking-tag { font-size: 0.8rem; color: var(--secondary); font-weight: 600; }
    .info-row { display: flex; justify-content: space-between; font-size: 0.88rem; margin-bottom: 0.5rem; }
    .lbl { color: var(--text-muted); }
    .val { font-weight: 600; text-align: right; }
    .highlight { background: rgba(16, 185, 129, 0.1); padding: 0.6rem; border-radius: 8px; }
    .text-primary { color: var(--primary); }
    .font-bold { font-weight: 800; }
    .card-actions { display: flex; gap: 0.75rem; margin-top: 1rem; }
    .modal-actions { display: flex; justify-content: flex-end; gap: 1rem; margin-top: 1.5rem; }
    .close-btn { background: none; border: none; color: #fff; font-size: 1.5rem; cursor: pointer; }
    .loading-box, .empty-card { text-align: center; padding: 4rem; color: var(--text-muted); }
    .empty-icon { font-size: 3rem; margin-bottom: 1rem; }
  `]
})
export class OperatorCancellationsComponent implements OnInit {
  private travelService = inject(TravelService);
  private toastService = inject(ToastService);

  cancellations = signal<Cancellation[]>([]);
  isLoading = signal(true);

  activeItem = signal<Cancellation | null>(null);
  showApproveModal = signal(false);
  showRejectModal = signal(false);

  refundAmount = 1500;
  refundMethod = 'UPI';
  refundTxnId = '';
  rejectionReason = '';

  ngOnInit() {
    this.loadCancellations();
  }

  loadCancellations() {
    this.isLoading.set(true);
    this.travelService.getOperatorCancellations().subscribe({
      next: (res) => {
        this.cancellations.set(res);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }

  openApproveModal(item: Cancellation) {
    this.activeItem.set(item);
    this.refundAmount = item.refundAmount || 1500;
    this.refundTxnId = 'REFUND_TXN_' + Math.floor(1000 + Math.random() * 9000);
    this.showApproveModal.set(true);
  }

  submitApprove() {
    const item = this.activeItem();
    if (!item) return;

    this.travelService
      .approveCancellation(item.cancellationId, {
        refundAmount: this.refundAmount,
        refundMethod: this.refundMethod,
        transactionId: this.refundTxnId,
      })
      .subscribe({
        next: () => {
          this.toastService.success('Refund approved successfully!');
          this.showApproveModal.set(false);
          this.loadCancellations();
        },
      });
  }

  openRejectModal(item: Cancellation) {
    this.activeItem.set(item);
    this.rejectionReason = 'Cancellation policy deadline exceeded.';
    this.showRejectModal.set(true);
  }

  submitReject() {
    const item = this.activeItem();
    if (!item) return;

    this.travelService
      .rejectCancellation(item.cancellationId, {
        rejectionReason: this.rejectionReason,
      })
      .subscribe({
        next: () => {
          this.toastService.warning('Cancellation request rejected.');
          this.showRejectModal.set(false);
          this.loadCancellations();
        },
      });
  }
}
