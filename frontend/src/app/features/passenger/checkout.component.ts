import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, FormArray, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { TravelService } from '../../core/services/travel.service';
import { ScheduleSeat, CreateBookingRequest } from '../../core/models/models';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-checkout',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  template: `
    <div class="page-container">
      <div class="header-bar">
        <a [routerLink]="['/schedules', scheduleId, 'seats']" class="btn btn-secondary btn-sm">← Back to Seat Selection</a>
        <h1 class="page-title">Passenger Details & Instant Checkout</h1>
      </div>

      <div class="checkout-layout">
        <!-- Passenger Forms FormArray -->
        <div class="glass-card checkout-card">
          <h3>Passenger Information</h3>
          <p class="subtitle">Please enter passenger details for each selected seat.</p>

          <form [formGroup]="checkoutForm" (ngSubmit)="onSubmit()">
            <div formArrayName="passengers">
              @for (seatGroup of passengerControls; track $index) {
                <div [formGroupName]="$index" class="passenger-card">
                  <div class="passenger-card-header">
                    <span class="seat-badge">Seat {{ selectedSeats[$index]?.seatNumber }}</span>
                    <span class="fare-tag">Fare: ₹{{ selectedSeats[$index]?.fare }}</span>
                  </div>

                  <div class="grid-3">
                    <div class="form-group">
                      <label class="form-label">Full Name</label>
                      <input type="text" formControlName="passengerName" class="form-control" placeholder="Passenger Name" />
                      @if (seatGroup.get('passengerName')?.touched && seatGroup.get('passengerName')?.invalid) {
                        <div class="form-error">Name is required</div>
                      }
                    </div>

                    <div class="form-group">
                      <label class="form-label">Age</label>
                      <input type="number" formControlName="age" class="form-control" placeholder="Age (e.g. 25)" />
                      @if (seatGroup.get('age')?.touched && seatGroup.get('age')?.invalid) {
                        <div class="form-error">Age must be > 0</div>
                      }
                    </div>

                    <div class="form-group">
                      <label class="form-label">Gender</label>
                      <select formControlName="gender" class="form-control">
                        <option value="Male">Male</option>
                        <option value="Female">Female</option>
                        <option value="Other">Other</option>
                      </select>
                    </div>
                  </div>
                </div>
              }
            </div>

            <div class="payment-method-selector">
              <label class="form-label">Payment Method (Instant Auto-Approval)</label>
              <select formControlName="paymentMethod" class="form-control">
                <option value="UPI">UPI (GooglePay / PhonePe / Paytm)</option>
                <option value="Card">Credit / Debit Card</option>
                <option value="NetBanking">Net Banking</option>
              </select>
            </div>

            <button type="submit" [disabled]="checkoutForm.invalid || isSubmitting()" class="btn btn-primary btn-block btn-lg">
              @if (isSubmitting()) {
                <span>Processing Instant Payment & Confirmation...</span>
              } @else {
                <span>Pay ₹{{ getTotalFare() }} & Instantly Confirm Ticket</span>
              }
            </button>
          </form>
        </div>

        <!-- Summary -->
        <div class="glass-card summary-card">
          <h3>Fare Summary</h3>
          <div class="divider"></div>

          <div class="summary-row">
            <span>Schedule ID</span>
            <span>#{{ scheduleId }}</span>
          </div>

          <div class="summary-row">
            <span>Seats Count</span>
            <span>{{ selectedSeats.length }} Seat(s)</span>
          </div>

          <div class="summary-row">
            <span>Selected Seats</span>
            <span class="seat-list">{{ getSeatNumbersList() }}</span>
          </div>

          <div class="divider"></div>

          <div class="total-row">
            <span>Total Payable</span>
            <span class="total-price">₹{{ getTotalFare() }}</span>
          </div>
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
    .checkout-layout {
      display: grid;
      grid-template-columns: 1fr 340px;
      gap: 2rem;
    }
    @media (max-width: 900px) {
      .checkout-layout { grid-template-columns: 1fr; }
    }
    .subtitle { color: var(--text-muted); font-size: 0.88rem; margin-bottom: 1.75rem; }
    .passenger-card {
      background: rgba(15, 23, 42, 0.6);
      border: 1px solid var(--border-color);
      border-radius: 14px;
      padding: 1.25rem;
      margin-bottom: 1.25rem;
    }
    .passenger-card-header {
      display: flex;
      justify-content: space-between;
      align-items: center;
      margin-bottom: 1rem;
    }
    .seat-badge {
      background: rgba(16, 185, 129, 0.15);
      color: #34d399;
      padding: 0.3rem 0.75rem;
      border-radius: 8px;
      font-weight: 700;
      font-size: 0.85rem;
    }
    .fare-tag { color: var(--text-muted); font-size: 0.85rem; font-weight: 600; }
    .payment-method-selector {
      margin-top: 1.5rem;
      margin-bottom: 1rem;
      padding: 1rem;
      background: rgba(16, 185, 129, 0.08);
      border: 1px solid rgba(16, 185, 129, 0.2);
      border-radius: 12px;
    }
    .btn-block { width: 100%; margin-top: 1rem; }
    .btn-lg { padding: 0.95rem; font-size: 1rem; }
    .summary-card h3 { font-size: 1.2rem; font-weight: 700; }
    .divider { height: 1px; background: var(--border-color); margin: 1.25rem 0; }
    .summary-row { display: flex; justify-content: space-between; margin-bottom: 0.85rem; color: var(--text-muted); font-size: 0.9rem; }
    .summary-row span:last-child { color: #fff; font-weight: 600; }
    .seat-list { color: var(--primary) !important; font-weight: 700 !important; }
    .total-row { display: flex; justify-content: space-between; align-items: center; }
    .total-price { font-size: 1.6rem; font-weight: 800; color: var(--primary); }
  `]
})
export class CheckoutComponent implements OnInit {
  private route = inject(ActivatedRoute);
  private router = inject(Router);
  private fb = inject(FormBuilder);
  private travelService = inject(TravelService);
  private toastService = inject(ToastService);

  scheduleId = 0;
  selectedSeats: ScheduleSeat[] = [];
  isSubmitting = signal(false);

  checkoutForm = this.fb.group({
    passengers: this.fb.array([]),
    paymentMethod: ['UPI', Validators.required],
  });

  get passengers(): FormArray {
    return this.checkoutForm.get('passengers') as FormArray;
  }

  get passengerControls(): FormGroup[] {
    return this.passengers.controls as FormGroup[];
  }

  ngOnInit() {
    this.scheduleId = Number(this.route.snapshot.paramMap.get('scheduleId'));
    const state = history.state;

    if (state && state.selectedSeats && state.selectedSeats.length > 0) {
      this.selectedSeats = state.selectedSeats;
    } else {
      this.selectedSeats = [{ scheduleId: this.scheduleId, busId: 1, seatNumber: 'A1', seatStatus: 'Available', fare: 1000 }];
    }

    this.initForm();
  }

  initForm() {
    this.passengers.clear();
    this.selectedSeats.forEach(() => {
      this.passengers.push(
        this.fb.group({
          passengerName: ['', Validators.required],
          age: [25, [Validators.required, Validators.min(1)]],
          gender: ['Male', Validators.required],
        })
      );
    });
  }

  getSeatNumbersList(): string {
    return this.selectedSeats.map((s) => s.seatNumber).join(', ');
  }

  getTotalFare(): number {
    return this.selectedSeats.reduce((sum, s) => sum + s.fare, 0);
  }

  onSubmit() {
    if (this.checkoutForm.invalid) {
      this.checkoutForm.markAllAsTouched();
      return;
    }

    this.isSubmitting.set(true);

    const passengerValues = this.checkoutForm.value.passengers as any[];
    const seatsPayload = this.selectedSeats.map((seat, index) => ({
      seatNumber: seat.seatNumber,
      passengerName: passengerValues[index].passengerName,
      age: Number(passengerValues[index].age),
      gender: passengerValues[index].gender,
    }));

    const payload: CreateBookingRequest = {
      scheduleId: this.scheduleId,
      seats: seatsPayload,
    };

    const method = this.checkoutForm.value.paymentMethod || 'UPI';

    // Step 1: Create Booking
    this.travelService.createBooking(payload).subscribe({
      next: (bookingRes) => {
        // Step 2: Auto-Create Payment -> Immediately Auto-Approved on Backend!
        this.travelService
          .createPayment({
            bookingId: bookingRes.bookingId,
            paymentMethod: method,
            transactionId: `AUTO_${Math.floor(100000 + Math.random() * 900000)}`,
          })
          .subscribe({
            next: () => {
              this.isSubmitting.set(false);
              this.toastService.success(`Booking & Payment Confirmed! Ticket #${bookingRes.bookingId} is ready.`);
              this.router.navigate(['/passenger/bookings']);
            },
            error: () => {
              this.isSubmitting.set(false);
              this.router.navigate(['/passenger/bookings']);
            },
          });
      },
      error: () => {
        this.isSubmitting.set(false);
      },
    });
  }
}
