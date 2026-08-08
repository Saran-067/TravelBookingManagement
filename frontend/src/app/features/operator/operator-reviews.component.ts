import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { TravelService } from '../../core/services/travel.service';
import { Review } from '../../core/models/models';

@Component({
  selector: 'app-operator-reviews',
  standalone: true,
  imports: [CommonModule],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1 class="page-title">Reviews Received</h1>
        <p class="page-subtitle">Passenger ratings and feedback for your fleet journeys</p>
      </div>

      @if (isLoading()) {
        <div class="loading-box">Loading customer reviews...</div>
      } @else if (reviews().length === 0) {
        <div class="glass-card empty-card">
          <div class="empty-icon">🌟</div>
          <h3>No Reviews Yet</h3>
          <p>You haven't received any customer feedback for your buses yet.</p>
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
                <span class="user-tag">User #{{ rev.userId }}</span>
              </div>

              <div class="comment-body">"{{ rev.comments }}"</div>

              <div class="card-footer">
                <span class="date-stamp">{{ rev.reviewDate | date:'medium' }}</span>
              </div>
            </div>
          }
        </div>
      }
    </div>
  `,
  styles: [`
    .reviews-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(320px, 1fr)); gap: 1.5rem; }
    .card-header { display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 1rem; }
    .booking-tag { font-weight: 700; color: var(--secondary); font-size: 0.88rem; display: block; margin-bottom: 0.2rem; }
    .user-tag { font-size: 0.78rem; color: var(--text-muted); font-weight: 600; }
    .star-rating { color: #475569; font-size: 1.25rem; }
    .star-rating .active { color: #f59e0b; }
    .comment-body { font-style: italic; color: #e2e8f0; font-size: 0.95rem; line-height: 1.5; background: rgba(15, 23, 42, 0.5); padding: 1rem; border-radius: 10px; margin-bottom: 1rem; }
    .card-footer { text-align: right; }
    .date-stamp { font-size: 0.78rem; color: var(--text-muted); }
    .loading-box, .empty-card { text-align: center; padding: 4rem; color: var(--text-muted); }
    .empty-icon { font-size: 3rem; margin-bottom: 1rem; }
  `]
})
export class OperatorReviewsComponent implements OnInit {
  private travelService = inject(TravelService);

  reviews = signal<Review[]>([]);
  isLoading = signal(true);

  ngOnInit() {
    this.travelService.getOperatorReviews().subscribe({
      next: (res) => {
        this.reviews.set(res);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }
}
