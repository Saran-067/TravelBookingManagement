import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { TravelService } from '../../core/services/travel.service';
import { User, BusType, Booking, Payment } from '../../core/models/models';

@Component({
  selector: 'app-admin-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink],
  template: `
    <div class="page-container">
      <div class="page-header">
        <h1 class="page-title">Admin Administration Console</h1>
        <p class="page-subtitle">Master oversight of users, bus operators, bus types master data, and system bookings</p>
      </div>

      <!-- Stat Cards Grid -->
      <div class="grid-4 mb-2">
        <div class="stat-card">
          <div class="stat-icon">👥</div>
          <div>
            <div class="stat-val">{{ users().length }}</div>
            <div class="stat-lbl">Registered Users</div>
          </div>
        </div>

        <div class="stat-card">
          <div class="stat-icon">🏷️</div>
          <div>
            <div class="stat-val">{{ busTypes().length }}</div>
            <div class="stat-lbl">Bus Types</div>
          </div>
        </div>

        <div class="stat-card">
          <div class="stat-icon">📋</div>
          <div>
            <div class="stat-val text-primary">{{ bookings().length }}</div>
            <div class="stat-lbl">Total Bookings</div>
          </div>
        </div>

        <div class="stat-card">
          <div class="stat-icon">💰</div>
          <div>
            <div class="stat-val text-secondary">₹{{ totalRevenue() }}</div>
            <div class="stat-lbl">Total System Revenue</div>
          </div>
        </div>
      </div>

      <!-- Admin Actions Grid -->
      <div class="grid-3 mt-2">
        <div class="glass-card action-card">
          <div class="action-icon">👥</div>
          <h3>User & Operator Management</h3>
          <p>Create new Bus Operator accounts, view user profiles, and toggle account activation status.</p>
          <a routerLink="/admin/users" class="btn btn-primary btn-sm">Manage Users →</a>
        </div>

        <div class="glass-card action-card">
          <div class="action-icon">🏷️</div>
          <h3>Master Bus Types</h3>
          <p>Configure master bus categories (AC Sleeper, Non AC Seater, Volvo Multi-Axle, etc.).</p>
          <a routerLink="/admin/bus-types" class="btn btn-primary btn-sm">Manage Bus Types →</a>
        </div>

        <div class="glass-card action-card">
          <div class="action-icon">📋</div>
          <h3>Global System Bookings</h3>
          <p>Inspect all passenger ticket bookings across all bus operators in real-time.</p>
          <a routerLink="/admin/bookings" class="btn btn-secondary btn-sm">View System Bookings →</a>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .mb-2 { margin-bottom: 2rem; }
    .mt-2 { margin-top: 1rem; }
    .text-primary { color: var(--primary) !important; }
    .text-secondary { color: var(--secondary) !important; }
    .action-card { display: flex; flex-direction: column; justify-content: space-between; height: 100%; }
    .action-icon { font-size: 2.2rem; margin-bottom: 0.75rem; }
    .action-card h3 { font-size: 1.15rem; font-weight: 700; color: #fff; margin-bottom: 0.4rem; }
    .action-card p { font-size: 0.85rem; color: var(--text-muted); margin-bottom: 1.25rem; }
  `]
})
export class AdminDashboardComponent implements OnInit {
  private travelService = inject(TravelService);

  users = signal<User[]>([]);
  busTypes = signal<BusType[]>([]);
  bookings = signal<Booking[]>([]);
  payments = signal<Payment[]>([]);

  totalRevenue = signal(0);

  ngOnInit() {
    this.travelService.getAllUsers().subscribe((u) => this.users.set(u));
    this.travelService.getBusTypes().subscribe((bt) => this.busTypes.set(bt));
    this.travelService.getAllBookingsAdmin().subscribe((b) => this.bookings.set(b));
    this.travelService.getAllPaymentsAdmin().subscribe((p) => {
      this.payments.set(p);
      const total = p
        .filter((x) => x.paymentStatus === 'Success')
        .reduce((sum, item) => sum + item.amount, 0);
      this.totalRevenue.set(total);
    });
  }
}
