import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TravelService } from '../../core/services/travel.service';
import { Review } from '../../core/models/models';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-my-reviews',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1 class="page-title">My Reviews & Ratings</h1>
        <p class="page-subtitle">Your published travel reviews and feedback for bus operators</p>
      </div>

      @if (isLoading()) {
        <div class="loading-box">Loading your reviews...</div>
      } @else if (reviews().length === 0) {
        <div class="glass-card empty-card">
          <div class="empty-icon">⭐</div>
          <h3>No Reviews Yet</h3>
          <p>Complete a journey and post your first review from "My Bookings".</p>
        </div>
      } @else {
        <div class="reviews-grid">
          @for (rev of reviews(); track rev.reviewId) {
            <div class="glass-card review-card">
              <div class="card-header">
                <div>
                  <span class="booking-tag">Booking #{{ rev.bookingId }}</span>
                  <div class="star-rating">
                    @for (star of [1,2,3,4,5]; track star) {
                      <span [class.active]="star <= rev.rating">★</span>
                    }
                  </div>
                </div>
                <button (click)="deleteReview(rev.reviewId)" class="btn btn-danger btn-sm">Delete</button>
              </div>

              <div class="comment-body">"{{ rev.comments }}"</div>

              <div class="card-footer">
                <span class="date-stamp">Reviewed on {{ rev.reviewDate | date:'mediumDate' }}</span>
              </div>
            </div>
          }
        </div>
      }
    </div>
  `,
  styles: [`
    .reviews-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(320px, 1fr));
      gap: 1.5rem;
    }
    .card-header {
      display: flex;
      justify-content: space-between;
      align-items: flex-start;
      margin-bottom: 1rem;
    }
    .booking-tag { font-weight: 700; color: var(--secondary); font-size: 0.88rem; display: block; margin-bottom: 0.2rem; }
    .star-rating { color: #475569; font-size: 1.25rem; }
    .star-rating .active { color: #f59e0b; }
    .comment-body {
      font-style: italic;
      color: #e2e8f0;
      font-size: 0.95rem;
      line-height: 1.5;
      background: rgba(15, 23, 42, 0.5);
      padding: 1rem;
      border-radius: 10px;
      margin-bottom: 1rem;
    }
    .card-footer { text-align: right; }
    .date-stamp { font-size: 0.78rem; color: var(--text-muted); }
    .loading-box, .empty-card { text-align: center; padding: 4rem; color: var(--text-muted); }
    .empty-icon { font-size: 3rem; margin-bottom: 1rem; }
  `]
})
export class MyReviewsComponent implements OnInit {
  private travelService = inject(TravelService);
  private toastService = inject(ToastService);

  reviews = signal<Review[]>([]);
  isLoading = signal(true);

  ngOnInit() {
    this.loadReviews();
  }

  loadReviews() {
    this.isLoading.set(true);
    this.travelService.getMyReviews().subscribe({
      next: (res) => {
        this.reviews.set(res);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }

  deleteReview(reviewId: number) {
    if (confirm('Are you sure you want to delete this review?')) {
      this.travelService.deleteReview(reviewId).subscribe({
        next: () => {
          this.toastService.success('Review deleted.');
          this.loadReviews();
        },
      });
    }
  }
}
