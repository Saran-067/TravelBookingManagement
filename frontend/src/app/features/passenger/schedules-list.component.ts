import { Component, OnInit, inject, signal, computed } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { TravelService } from '../../core/services/travel.service';
import { Schedule, City } from '../../core/models/models';
import { StatusBadgeComponent } from '../../shared/components/status-badge.component';

@Component({
  selector: 'app-schedules-list',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink, StatusBadgeComponent],
  template: `
    <div class="page-container">
      <!-- Search Banner -->
      <div class="glass-card search-banner">
        <div class="banner-header">
          <h1>Find Your Perfect Bus Journey</h1>
          <p>Search routes, compare prices, and pick your favorite seat in real-time</p>
        </div>

        <div class="search-form">
          <div class="search-field">
            <label>Source City</label>
            <select [(ngModel)]="selectedSource" class="form-control">
              <option value="">All Sources</option>
              @for (city of cities(); track city.cityId) {
                <option [value]="city.cityName">{{ city.cityName }}</option>
              }
            </select>
          </div>

          <div class="search-field">
            <label>Destination City</label>
            <select [(ngModel)]="selectedDestination" class="form-control">
              <option value="">All Destinations</option>
              @for (city of cities(); track city.cityId) {
                <option [value]="city.cityName">{{ city.cityName }}</option>
              }
            </select>
          </div>

          <div class="search-field">
            <label>Travel Date</label>
            <input type="date" [(ngModel)]="selectedDate" class="form-control" />
          </div>

          <button (click)="clearFilters()" class="btn btn-secondary btn-clear">Clear Filters</button>
        </div>
      </div>

      <!-- Schedule Results -->
      <div class="results-section">
        <div class="results-header">
          <h2>Available Schedules ({{ filteredSchedules().length }})</h2>
        </div>

        @if (isLoading()) {
          <div class="loading-state">
            <div class="spinner"></div>
            <p>Loading available bus schedules...</p>
          </div>
        } @else if (filteredSchedules().length === 0) {
          <div class="glass-card empty-state">
            <div class="empty-icon">🚌</div>
            <h3>No Schedules Found</h3>
            <p>Try adjusting your search criteria or cities.</p>
          </div>
        } @else {
          <div class="schedules-grid">
            @for (sched of filteredSchedules(); track sched.scheduleId) {
              <div class="glass-card schedule-card">
                <div class="card-header">
                  <div class="route-title">
                    <span class="city-pill">{{ sched.sourceCityName || 'City' }}</span>
                    <span class="arrow">➔</span>
                    <span class="city-pill">{{ sched.destinationCityName || 'City' }}</span>
                  </div>
                  <app-status-badge [status]="sched.scheduleStatus"></app-status-badge>
                </div>

                <div class="card-body">
                  <div class="info-row">
                    <span class="info-label">Bus Reg:</span>
                    <span class="info-value text-accent">{{ sched.registrationNumber || 'TN01AB4567' }}</span>
                  </div>
                  <div class="info-row">
                    <span class="info-label">Driver:</span>
                    <span class="info-value">{{ sched.driverName || 'Assigned Driver' }}</span>
                  </div>
                  <div class="timing-box">
                    <div class="time-block">
                      <span class="time-label">Departure</span>
                      <span class="time-val">{{ sched.departureDateTime | date:'medium' }}</span>
                    </div>
                    <div class="time-block right">
                      <span class="time-label">Arrival</span>
                      <span class="time-val">{{ sched.arrivalDateTime | date:'medium' }}</span>
                    </div>
                  </div>
                </div>

                <div class="card-footer">
                  <a [routerLink]="['/schedules', sched.scheduleId, 'seats']" class="btn btn-primary btn-block">
                    View Seats & Book
                  </a>
                </div>
              </div>
            }
          </div>
        }
      </div>
    </div>
  `,
  styles: [`
    .search-banner {
      background: linear-gradient(135deg, rgba(16, 185, 129, 0.15), rgba(59, 130, 246, 0.15));
      margin-bottom: 2.5rem;
      padding: 2.5rem;
    }
    .banner-header h1 {
      font-size: 2rem;
      font-weight: 800;
      color: #fff;
    }
    .banner-header p {
      color: var(--text-muted);
      margin-top: 0.25rem;
      margin-bottom: 1.75rem;
    }
    .search-form {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(200px, 1fr));
      gap: 1.25rem;
      align-items: end;
    }
    .search-field label {
      display: block;
      font-size: 0.8rem;
      font-weight: 600;
      color: var(--text-muted);
      margin-bottom: 0.4rem;
    }
    .btn-clear {
      height: 46px;
    }
    .results-header {
      margin-bottom: 1.5rem;
    }
    .results-header h2 {
      font-size: 1.4rem;
      font-weight: 700;
    }
    .schedules-grid {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(340px, 1fr));
      gap: 1.5rem;
    }
    .schedule-card {
      display: flex;
      flex-direction: column;
      justify-content: space-between;
    }
    .card-header {
      display: flex;
      align-items: center;
      justify-content: space-between;
      margin-bottom: 1.25rem;
      padding-bottom: 1rem;
      border-bottom: 1px solid var(--border-color);
    }
    .route-title {
      display: flex;
      align-items: center;
      gap: 0.6rem;
    }
    .city-pill {
      font-size: 1.05rem;
      font-weight: 700;
      color: #fff;
    }
    .arrow {
      color: var(--primary);
    }
    .info-row {
      display: flex;
      justify-content: space-between;
      margin-bottom: 0.6rem;
      font-size: 0.88rem;
    }
    .info-label { color: var(--text-muted); }
    .info-value { font-weight: 600; }
    .text-accent { color: var(--secondary); }
    .timing-box {
      display: flex;
      justify-content: space-between;
      background: rgba(15, 23, 42, 0.6);
      padding: 0.85rem;
      border-radius: 10px;
      margin: 1rem 0;
    }
    .time-block {
      display: flex;
      flex-direction: column;
    }
    .time-block.right { text-align: right; }
    .time-label { font-size: 0.72rem; color: var(--text-muted); text-transform: uppercase; }
    .time-val { font-size: 0.85rem; font-weight: 600; color: #fff; }
    .btn-block { width: 100%; margin-top: 0.5rem; }
    .empty-state {
      text-align: center;
      padding: 4rem 2rem;
    }
    .empty-icon { font-size: 3rem; margin-bottom: 1rem; }
    .loading-state {
      text-align: center;
      padding: 4rem;
      color: var(--text-muted);
    }
  `]
})
export class SchedulesListComponent implements OnInit {
  private travelService = inject(TravelService);

  schedules = signal<Schedule[]>([]);
  cities = signal<City[]>([]);
  isLoading = signal(true);

  selectedSource = '';
  selectedDestination = '';
  selectedDate = '';

  filteredSchedules = computed(() => {
    return this.schedules().filter((s) => {
      const matchSource = !this.selectedSource || (s.sourceCityName || '').toLowerCase().includes(this.selectedSource.toLowerCase());
      const matchDest = !this.selectedDestination || (s.destinationCityName || '').toLowerCase().includes(this.selectedDestination.toLowerCase());
      const matchDate = !this.selectedDate || (s.departureDateTime || '').startsWith(this.selectedDate);
      return matchSource && matchDest && matchDate;
    });
  });

  ngOnInit() {
    this.travelService.getCities().subscribe((c) => this.cities.set(c));
    this.travelService.getSchedules().subscribe({
      next: (res) => {
        this.schedules.set(res);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }

  clearFilters() {
    this.selectedSource = '';
    this.selectedDestination = '';
    this.selectedDate = '';
  }
}
