import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TravelService } from '../../core/services/travel.service';
import { Booking } from '../../core/models/models';
import { StatusBadgeComponent } from '../../shared/components/status-badge.component';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-my-bookings',
  standalone: true,
  imports: [CommonModule, FormsModule, StatusBadgeComponent],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1 class="page-title">My Bookings</h1>
        <p class="page-subtitle">Manage your booked tickets, process pending payments, request refunds or post reviews</p>
      </div>

      @if (isLoading()) {
        <div class="loading-box">Loading your bookings...</div>
      } @else if (bookings().length === 0) {
        <div class="glass-card empty-card">
          <div class="empty-icon">🎟️</div>
          <h3>No Bookings Found</h3>
          <p>You haven't booked any bus tickets yet.</p>
        </div>
      } @else {
        <div class="bookings-grid">
          @for (booking of bookings(); track booking.bookingId) {
            <div class="glass-card booking-card">
              <div class="card-top">
                <div>
                  <span class="booking-id">Booking #{{ booking.bookingId }}</span>
                  <span class="booking-date">{{ booking.bookingDate | date:'mediumDate' }}</span>
                </div>
                <app-status-badge [status]="booking.bookingStatus"></app-status-badge>
              </div>

              <div class="card-middle">
                <div class="detail-item">
                  <span class="lbl">Schedule</span>
                  <span class="val">#{{ booking.scheduleId }}</span>
                </div>
                <div class="detail-item">
                  <span class="lbl">Seats Count</span>
                  <span class="val">{{ booking.noOfSeats }} Seat(s)</span>
                </div>
                <div class="detail-item">
                  <span class="lbl">Total Amount</span>
                  <span class="val text-primary font-bold">₹{{ booking.totalAmount }}</span>
                </div>
              </div>

              <div class="card-actions">
                @if (booking.bookingStatus === 'PaymentPending') {
                  <button (click)="openPaymentModal(booking)" class="btn btn-primary btn-sm">
                    💳 Pay Now
                  </button>
                }

                @if (booking.bookingStatus === 'Confirmed') {
                  <button (click)="openCancelModal(booking)" class="btn btn-danger btn-sm">
                    ↩️ Cancel Ticket
                  </button>
                }

                @if (booking.bookingStatus === 'Completed' || booking.bookingStatus === 'Confirmed') {
                  <button (click)="openReviewModal(booking)" class="btn btn-secondary btn-sm">
                    ⭐ Add Review
                  </button>
                }
              </div>
            </div>
          }
        </div>
      }

      <!-- Payment Modal -->
      @if (showPaymentModal()) {
        <div class="modal-overlay">
          <div class="modal-content">
            <div class="modal-header">
              <h3 class="modal-title">Complete Payment for #{{ activeBooking()?.bookingId }}</h3>
              <button (click)="showPaymentModal.set(false)" class="close-btn">×</button>
            </div>

            <div class="form-group">
              <label class="form-label">Total Amount to Pay</label>
              <div class="amount-display">₹{{ activeBooking()?.totalAmount }}</div>
            </div>

            <div class="form-group">
              <label class="form-label">Payment Method</label>
              <select [(ngModel)]="paymentMethod" class="form-control">
                <option value="UPI">UPI (GooglePay / PhonePe / Paytm)</option>
                <option value="Card">Credit / Debit Card</option>
                <option value="NetBanking">Net Banking</option>
              </select>
            </div>

            <div class="form-group">
              <label class="form-label">Transaction Reference / UTR Number</label>
              <input type="text" [(ngModel)]="transactionId" class="form-control" placeholder="e.g. TXN98765432" />
            </div>

            <div class="modal-actions">
              <button (click)="showPaymentModal.set(false)" class="btn btn-secondary">Cancel</button>
              <button (click)="submitPayment()" [disabled]="!transactionId" class="btn btn-primary">
                Submit Payment
              </button>
            </div>
          </div>
        </div>
      }

      <!-- Cancellation Modal -->
      @if (showCancelModal()) {
        <div class="modal-overlay">
          <div class="modal-content">
            <div class="modal-header">
              <h3 class="modal-title">Request Cancellation for #{{ activeBooking()?.bookingId }}</h3>
              <button (click)="showCancelModal.set(false)" class="close-btn">×</button>
            </div>

            <div class="form-group">
              <label class="form-label">Reason for Cancellation</label>
              <textarea
                [(ngModel)]="cancelReason"
                class="form-control"
                rows="3"
                placeholder="Change of travel plans, unexpected emergency..."
              ></textarea>
            </div>

            <div class="modal-actions">
              <button (click)="showCancelModal.set(false)" class="btn btn-secondary">Keep Ticket</button>
              <button (click)="submitCancellation()" [disabled]="!cancelReason" class="btn btn-danger">
                Submit Request
              </button>
            </div>
          </div>
        </div>
      }

      <!-- Review Modal -->
      @if (showReviewModal()) {
        <div class="modal-overlay">
          <div class="modal-content">
            <div class="modal-header">
              <h3 class="modal-title">Review Journey #{{ activeBooking()?.bookingId }}</h3>
              <button (click)="showReviewModal.set(false)" class="close-btn">×</button>
            </div>

            <div class="form-group">
              <label class="form-label">Rating (1 to 5 Stars)</label>
              <select [(ngModel)]="rating" class="form-control">
                <option [ngValue]="5">5 - Excellent ★★★★★</option>
                <option [ngValue]="4">4 - Very Good ★★★★☆</option>
                <option [ngValue]="3">3 - Good ★★★☆☆</option>
                <option [ngValue]="2">2 - Fair ★★☆☆☆</option>
                <option [ngValue]="1">1 - Poor ★☆☆☆☆</option>
              </select>
            </div>

            <div class="form-group">
              <label class="form-label">Comments / Feedback</label>
              <textarea
                [(ngModel)]="comments"
                class="form-control"
                rows="3"
                placeholder="Clean bus, punctual timing, courteous driver..."
              ></textarea>
            </div>

            <div class="modal-actions">
              <button (click)="showReviewModal.set(false)" class="btn btn-secondary">Close</button>
              <button (click)="submitReview()" [disabled]="!comments" class="btn btn-primary">
                Post Review
              </button>
            </div>
          </div>
        </div>
      }
    </div>
  `,
  styles: [`
    .bookings-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(340px, 1fr));
      gap: 1.5rem;
    }
    .booking-card {
      display: flex;
      flex-direction: column;
      justify-content: space-between;
    }
    .card-top {
      display: flex;
      justify-content: space-between;
      align-items: flex-start;
      margin-bottom: 1.25rem;
    }
    .booking-id {
      display: block;
      font-size: 1.1rem;
      font-weight: 800;
      color: #fff;
    }
    .booking-date {
      font-size: 0.78rem;
      color: var(--text-muted);
    }
    .card-middle {
      background: rgba(15, 23, 42, 0.6);
      border-radius: 12px;
      padding: 1rem;
      margin-bottom: 1.25rem;
    }
    .detail-item {
      display: flex;
      justify-content: space-between;
      font-size: 0.88rem;
      margin-bottom: 0.4rem;
    }
    .detail-item:last-child { margin-bottom: 0; }
    .lbl { color: var(--text-muted); }
    .val { font-weight: 600; }
    .text-primary { color: var(--primary); }
    .font-bold { font-weight: 800; }
    .card-actions {
      display: flex;
      gap: 0.75rem;
      flex-wrap: wrap;
    }
    .amount-display {
      font-size: 1.5rem;
      font-weight: 800;
      color: var(--primary);
    }
    .modal-actions {
      display: flex;
      justify-content: flex-end;
      gap: 1rem;
      margin-top: 1.5rem;
    }
    .close-btn {
      background: none;
      border: none;
      color: #fff;
      font-size: 1.5rem;
      cursor: pointer;
    }
    .loading-box, .empty-card {
      text-align: center;
      padding: 4rem;
      color: var(--text-muted);
    }
    .empty-icon { font-size: 3rem; margin-bottom: 1rem; }
  `]
})
export class MyBookingsComponent implements OnInit {
  private travelService = inject(TravelService);
  private toastService = inject(ToastService);

  bookings = signal<Booking[]>([]);
  isLoading = signal(true);

  activeBooking = signal<Booking | null>(null);
  showPaymentModal = signal(false);
  showCancelModal = signal(false);
  showReviewModal = signal(false);

  // Form states
  paymentMethod = 'UPI';
  transactionId = '';
  cancelReason = '';
  rating = 5;
  comments = '';

  ngOnInit() {
    this.loadBookings();
  }

  loadBookings() {
    this.isLoading.set(true);
    this.travelService.getMyBookings().subscribe({
      next: (res) => {
        this.bookings.set(res);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }

  openPaymentModal(booking: Booking) {
    this.activeBooking.set(booking);
    this.transactionId = 'TXN' + Math.floor(100000 + Math.random() * 900000);
    this.showPaymentModal.set(true);
  }

  submitPayment() {
    const booking = this.activeBooking();
    if (!booking) return;

    this.travelService
      .createPayment({
        bookingId: booking.bookingId,
        paymentMethod: this.paymentMethod,
        transactionId: this.transactionId,
      })
      .subscribe({
        next: () => {
          this.toastService.success('Payment submitted! Awaiting operator approval.');
          this.showPaymentModal.set(false);
          this.loadBookings();
        },
      });
  }

  openCancelModal(booking: Booking) {
    this.activeBooking.set(booking);
    this.cancelReason = '';
    this.showCancelModal.set(true);
  }

  submitCancellation() {
    const booking = this.activeBooking();
    if (!booking) return;

    this.travelService
      .requestCancellation({
        bookingId: booking.bookingId,
        cancelReason: this.cancelReason,
      })
      .subscribe({
        next: () => {
          this.toastService.success('Cancellation requested successfully.');
          this.showCancelModal.set(false);
          this.loadBookings();
        },
      });
  }

  openReviewModal(booking: Booking) {
    this.activeBooking.set(booking);
    this.rating = 5;
    this.comments = '';
    this.showReviewModal.set(true);
  }

  submitReview() {
    const booking = this.activeBooking();
    if (!booking) return;

    this.travelService
      .createReview({
        bookingId: booking.bookingId,
        rating: this.rating,
        comments: this.comments,
      })
      .subscribe({
        next: () => {
          this.toastService.success('Review posted successfully!');
          this.showReviewModal.set(false);
          this.loadBookings();
        },
      });
  }
}
