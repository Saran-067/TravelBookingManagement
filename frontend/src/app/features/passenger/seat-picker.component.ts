import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { TravelService } from '../../core/services/travel.service';
import { ScheduleSeat } from '../../core/models/models';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-seat-picker',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div class="page-container">
      <div class="header-bar">
        <a routerLink="/schedules" class="btn btn-secondary btn-sm">← Back to Schedules</a>
        <h1 class="page-title">Interactive Bus Seat Map</h1>
      </div>

      <div class="seat-picker-layout">
        <!-- Seat Map Container -->
        <div class="glass-card bus-container">
          <!-- Steering wheel cabin -->
          <div class="driver-cabin">
            <span class="steering-icon">☸️</span>
            <span class="driver-text">Driver Cabin</span>
          </div>

          <!-- Legend -->
          <div class="seat-legend">
            <div class="legend-item"><span class="seat-box available"></span> Available</div>
            <div class="legend-item"><span class="seat-box selected"></span> Selected</div>
            <div class="legend-item"><span class="seat-box booked"></span> Booked / Reserved</div>
            <div class="legend-item"><span class="seat-box blocked"></span> Blocked</div>
          </div>

          @if (isLoading()) {
            <div class="loading-box">Loading available seats...</div>
          } @else if (seats().length === 0) {
            <div class="empty-box">No seats available for this schedule yet.</div>
          } @else {
            <div class="seats-grid">
              @for (seat of seats(); track seat.seatNumber) {
                <button
                  class="seat-btn"
                  [ngClass]="getSeatClass(seat)"
                  [disabled]="isSeatDisabled(seat)"
                  (click)="toggleSeat(seat)"
                >
                  <span class="seat-num">{{ seat.seatNumber }}</span>
                  <span class="seat-price">₹{{ seat.fare }}</span>
                </button>
              }
            </div>
          }
        </div>

        <!-- Order Summary Sidebar -->
        <div class="glass-card summary-sidebar">
          <h3>Booking Summary</h3>
          <div class="summary-divider"></div>

          <div class="summary-row">
            <span class="summary-label">Schedule ID:</span>
            <span class="summary-val">#{{ scheduleId }}</span>
          </div>

          <div class="summary-row">
            <span class="summary-label">Selected Seats:</span>
            <span class="summary-val text-primary">
              {{ selectedSeatNumbers().length > 0 ? selectedSeatNumbers().join(', ') : 'None' }}
            </span>
          </div>

          <div class="summary-row">
            <span class="summary-label">Total Seats:</span>
            <span class="summary-val">{{ totalSeatCount() }}</span>
          </div>

          <div class="summary-divider"></div>

          <div class="total-row">
            <span class="total-label">Total Amount:</span>
            <span class="total-amount">₹{{ totalAmount() }}</span>
          </div>

          <button
            class="btn btn-primary btn-block btn-lg"
            [disabled]="selectedSeatNumbers().length === 0"
            (click)="proceedToCheckout()"
          >
            Proceed to Checkout ({{ totalSeatCount() }})
          </button>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .header-bar {
      display: flex;
      align-items: center;
      gap: 1.5rem;
      margin-bottom: 2rem;
    }
    .seat-picker-layout {
      display: grid;
      grid-template-columns: 1fr 340px;
      gap: 2rem;
    }
    @media (max-width: 900px) {
      .seat-picker-layout { grid-template-columns: 1fr; }
    }
    .bus-container {
      padding: 2.5rem;
      background: rgba(15, 23, 42, 0.7);
    }
    .driver-cabin {
      display: flex;
      align-items: center;
      gap: 0.5rem;
      padding: 0.8rem 1.25rem;
      background: rgba(255, 255, 255, 0.04);
      border-radius: 12px;
      border: 1px dashed rgba(255, 255, 255, 0.15);
      margin-bottom: 2rem;
      color: var(--text-muted);
      font-weight: 600;
      width: max-content;
    }
    .steering-icon { font-size: 1.3rem; }
    .seat-legend {
      display: flex;
      gap: 1.25rem;
      flex-wrap: wrap;
      margin-bottom: 2rem;
      padding-bottom: 1.25rem;
      border-bottom: 1px solid var(--border-color);
    }
    .legend-item {
      display: flex;
      align-items: center;
      gap: 0.5rem;
      font-size: 0.82rem;
      color: var(--text-muted);
    }
    .seat-box {
      width: 18px;
      height: 18px;
      border-radius: 4px;
    }
    .seat-box.available { background: rgba(16, 185, 129, 0.2); border: 1px solid #10b981; }
    .seat-box.selected { background: #10b981; border: 1px solid #34d399; }
    .seat-box.booked { background: rgba(255, 255, 255, 0.1); border: 1px solid rgba(255, 255, 255, 0.2); }
    .seat-box.blocked { background: rgba(239, 68, 68, 0.2); border: 1px solid #ef4444; }

    .seats-grid {
      display: grid;
      grid-template-columns: repeat(auto-fill, minmax(85px, 1fr));
      gap: 1rem;
    }
    .seat-btn {
      display: flex;
      flex-direction: column;
      align-items: center;
      justify-content: center;
      padding: 0.85rem 0.5rem;
      border-radius: 12px;
      cursor: pointer;
      border: 1px solid var(--border-color);
      background: rgba(255, 255, 255, 0.04);
      color: #fff;
      transition: all 0.2s ease;
    }
    .seat-btn:hover:not(:disabled) {
      transform: translateY(-2px);
      border-color: var(--primary);
    }
    .seat-btn.available {
      background: rgba(16, 185, 129, 0.12);
      border-color: rgba(16, 185, 129, 0.4);
      color: #34d399;
    }
    .seat-btn.selected {
      background: linear-gradient(135deg, #10b981, #059669);
      border-color: #34d399;
      color: #ffffff;
      box-shadow: 0 4px 14px var(--primary-glow);
    }
    .seat-btn:disabled {
      opacity: 0.4;
      cursor: not-allowed;
      background: rgba(255, 255, 255, 0.03);
    }
    .seat-num { font-weight: 800; font-size: 1rem; }
    .seat-price { font-size: 0.72rem; opacity: 0.85; margin-top: 0.2rem; }

    .summary-sidebar {
      height: max-content;
    }
    .summary-sidebar h3 { font-size: 1.2rem; font-weight: 700; }
    .summary-divider {
      height: 1px;
      background: var(--border-color);
      margin: 1.25rem 0;
    }
    .summary-row {
      display: flex;
      justify-content: space-between;
      margin-bottom: 0.85rem;
      font-size: 0.9rem;
    }
    .summary-label { color: var(--text-muted); }
    .summary-val { font-weight: 600; }
    .text-primary { color: var(--primary); }
    .total-row {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 1.5rem;
    }
    .total-label { font-size: 1.05rem; font-weight: 700; color: #fff; }
    .total-amount { font-size: 1.6rem; font-weight: 800; color: var(--primary); }
    .btn-lg { width: 100%; padding: 0.95rem; font-size: 1rem; }
    .loading-box, .empty-box {
      text-align: center;
      padding: 3rem;
      color: var(--text-muted);
    }
  `]
})
export class SeatPickerComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private travelService = inject(TravelService);
  private toastService = inject(ToastService);

  scheduleId = 0;
  seats = signal<ScheduleSeat[]>([]);
  selectedSeats = signal<ScheduleSeat[]>([]);
  isLoading = signal(true);

  selectedSeatNumbers = computed(() => this.selectedSeats().map((s) => s.seatNumber));
  totalSeatCount = computed(() => this.selectedSeats().length);
  totalAmount = computed(() => this.selectedSeats().reduce((sum, s) => sum + s.fare, 0));

  ngOnInit() {
    this.scheduleId = Number(this.route.snapshot.paramMap.get('scheduleId'));
    if (this.scheduleId) {
      this.loadSeats();
    }
  }

  loadSeats() {
    this.isLoading.set(true);
    this.travelService.getAvailableScheduleSeats(this.scheduleId).subscribe({
      next: (res) => {
        this.seats.set(res);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }

  getSeatClass(seat: ScheduleSeat): string {
    const isSelected = this.selectedSeats().some((s) => s.seatNumber === seat.seatNumber);
    if (isSelected) return 'selected';
    return (seat.seatStatus || 'available').toLowerCase();
  }

  isSeatDisabled(seat: ScheduleSeat): boolean {
    const status = (seat.seatStatus || '').toLowerCase();
    return status === 'booked' || status === 'reserved' || status === 'blocked' || status === 'unavailable';
  }

  toggleSeat(seat: ScheduleSeat) {
    const exists = this.selectedSeats().some((s) => s.seatNumber === seat.seatNumber);
    if (exists) {
      this.selectedSeats.update((list) => list.filter((s) => s.seatNumber !== seat.seatNumber));
    } else {
      if (this.selectedSeats().length >= 6) {
        this.toastService.warning('Maximum 6 seats per booking.');
        return;
      }
      this.selectedSeats.update((list) => [...list, seat]);
    }
  }

  proceedToCheckout() {
    if (this.selectedSeats().length === 0) return;

    this.router.navigate(['/schedules', this.scheduleId, 'checkout'], {
      state: { selectedSeats: this.selectedSeats() },
    });
  }
}
