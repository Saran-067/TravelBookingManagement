import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { TravelService } from '../../core/services/travel.service';
import { Bus, Schedule, Payment, Cancellation } from '../../core/models/models';

@Component({
  selector: 'app-operator-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1 class="page-title">Operator Control Center</h1>
        <p class="page-subtitle">Manage buses, schedules, driver assignments, payments, and refunds</p>
      </div>

      <!-- Stat Cards Grid -->
      <div class="grid-4 mb-2">
        <div class="stat-card">
          <div class="stat-icon">🚍</div>
          <div>
            <div class="stat-val">{{ buses().length }}</div>
            <div class="stat-lbl">My Buses</div>
          </div>
        </div>

        <div class="stat-card">
          <div class="stat-icon">📅</div>
          <div>
            <div class="stat-val">{{ schedules().length }}</div>
            <div class="stat-lbl">Active Schedules</div>
          </div>
        </div>

        <div class="stat-card">
          <div class="stat-icon">💳</div>
          <div>
            <div class="stat-val text-warning">{{ pendingPaymentsCount() }}</div>
            <div class="stat-lbl">Pending Payments</div>
          </div>
        </div>

        <div class="stat-card">
          <div class="stat-icon">↩️</div>
          <div>
            <div class="stat-val text-danger">{{ pendingCancellationsCount() }}</div>
            <div class="stat-lbl">Cancellation Requests</div>
          </div>
        </div>
      </div>

      <!-- Quick Action Management Cards -->
      <div class="grid-3 mt-2">
        <div class="glass-card action-card">
          <div class="action-icon">🚍</div>
          <h3>Bus Fleet Management</h3>
          <p>Add new buses to your fleet, configure registration numbers and total seat capacity.</p>
          <a routerLink="/operator/buses" class="btn btn-primary btn-sm">Manage Fleet →</a>
        </div>

        <div class="glass-card action-card">
          <div class="action-icon">📅</div>
          <h3>Schedules & Routes</h3>
          <p>Create trip schedules, assign drivers, set departure/arrival times and populate seats.</p>
          <a routerLink="/operator/schedules" class="btn btn-primary btn-sm">Manage Schedules →</a>
        </div>

        <div class="glass-card action-card">
          <div class="action-icon">💰</div>
          <h3>Payment Approval</h3>
          <p>Verify customer transaction IDs and confirm seat bookings with one click.</p>
          <a routerLink="/operator/payments" class="btn btn-primary btn-sm">Review Payments →</a>
        </div>

        <div class="glass-card action-card">
          <div class="action-icon">👨‍✈️</div>
          <h3>Driver Accounts</h3>
          <p>Register new driver credentials to assign them to bus schedules.</p>
          <a routerLink="/operator/drivers" class="btn btn-secondary btn-sm">Create Driver →</a>
        </div>

        <div class="glass-card action-card">
          <div class="action-icon">↩️</div>
          <h3>Refund Approvals</h3>
          <p>Process cancellation requests, specify refund amount and transaction details.</p>
          <a routerLink="/operator/cancellations" class="btn btn-secondary btn-sm">View Requests →</a>
        </div>

        <div class="glass-card action-card">
          <div class="action-icon">⭐</div>
          <h3>Bus Reviews</h3>
          <p>Read ratings and customer feedback left by passengers for your journeys.</p>
          <a routerLink="/operator/reviews" class="btn btn-secondary btn-sm">View Feedback →</a>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .mb-2 { margin-bottom: 2rem; }
    .mt-2 { margin-top: 1rem; }
    .text-warning { color: #f59e0b !important; }
    .text-danger { color: #ef4444 !important; }
    .action-card {
      display: flex;
      flex-direction: column;
      justify-content: space-between;
      height: 100%;
    }
    .action-icon { font-size: 2.2rem; margin-bottom: 0.75rem; }
    .action-card h3 { font-size: 1.15rem; font-weight: 700; color: #fff; margin-bottom: 0.4rem; }
    .action-card p { font-size: 0.85rem; color: var(--text-muted); margin-bottom: 1.25rem; }
  `]
})
export class OperatorDashboardComponent implements OnInit {
  private travelService = inject(TravelService);

  buses = signal<Bus[]>([]);
  schedules = signal<Schedule[]>([]);
  payments = signal<Payment[]>([]);
  cancellations = signal<Cancellation[]>([]);

  pendingPaymentsCount = signal(0);
  pendingCancellationsCount = signal(0);

  ngOnInit() {
    this.travelService.getMyBuses().subscribe((b) => this.buses.set(b));
    this.travelService.getMySchedules().subscribe((s) => this.schedules.set(s));
    this.travelService.getOperatorPayments().subscribe((p) => {
      this.payments.set(p);
      this.pendingPaymentsCount.set(p.filter((x) => x.paymentStatus === 'Pending').length);
    });
    this.travelService.getOperatorCancellations().subscribe((c) => {
      this.cancellations.set(c);
      this.pendingCancellationsCount.set(c.filter((x) => x.status === 'Requested').length);
    });
  }
}
