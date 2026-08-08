import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { TravelService } from '../../core/services/travel.service';
import { Schedule, Bus, RouteModel } from '../../core/models/models';
import { StatusBadgeComponent } from '../../shared/components/status-badge.component';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-manage-schedules',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, StatusBadgeComponent],
  template: `
    <div class="page-container">
      <div class="page-header flex-between">
        <div>
          <h1 class="page-title">Trip Schedules & Routes</h1>
          <p class="page-subtitle">Schedule bus journeys, assign drivers, and populate seat availability</p>
        </div>
        <button (click)="openScheduleModal()" class="btn btn-primary">
          + Create New Schedule
        </button>
      </div>

      @if (isLoading()) {
        <div class="loading-box">Loading schedules...</div>
      } @else if (schedules().length === 0) {
        <div class="glass-card empty-card">
          <div class="empty-icon">📅</div>
          <h3>No Schedules Created</h3>
          <p>Create a schedule to make tickets available to passengers.</p>
        </div>
      } @else {
        <div class="schedules-grid">
          @for (sched of schedules(); track sched.scheduleId) {
            <div class="glass-card schedule-card">
              <div class="card-header">
                <div>
                  <span class="sched-id">Schedule #{{ sched.scheduleId }}</span>
                  <span class="route-info">{{ sched.sourceCityName || 'City' }} ➔ {{ sched.destinationCityName || 'City' }}</span>
                </div>
                <app-status-badge [status]="sched.scheduleStatus"></app-status-badge>
              </div>

              <div class="card-body">
                <div class="info-row">
                  <span class="lbl">Bus Registration:</span>
                  <span class="val text-accent">{{ sched.registrationNumber || 'Bus #' + sched.busId }}</span>
                </div>
                <div class="info-row">
                  <span class="lbl">Driver ID:</span>
                  <span class="val">{{ sched.driverName || '#' + sched.driverId }}</span>
                </div>
                <div class="timing-block">
                  <div>
                    <span class="t-lbl">Departure</span>
                    <span class="t-val">{{ sched.departureDateTime | date:'short' }}</span>
                  </div>
                  <div>
                    <span class="t-lbl">Arrival</span>
                    <span class="t-val">{{ sched.arrivalDateTime | date:'short' }}</span>
                  </div>
                </div>
              </div>

              <div class="card-actions">
                <button (click)="populateSeats(sched.scheduleId)" class="btn btn-secondary btn-sm">
                  💺 Populate Seats From Bus
                </button>
              </div>
            </div>
          }
        </div>
      }

      <!-- Create Schedule Modal -->
      @if (showModal()) {
        <div class="modal-overlay">
          <div class="modal-content">
            <div class="modal-header">
              <h3 class="modal-title">Create Trip Schedule</h3>
              <button (click)="showModal.set(false)" class="close-btn">×</button>
            </div>

            <form [formGroup]="scheduleForm" (ngSubmit)="submitSchedule()">
              <div class="form-group">
                <label class="form-label">Select Bus</label>
                <select formControlName="busId" class="form-control">
                  @for (bus of buses(); track bus.busId) {
                    <option [value]="bus.busId">{{ bus.registrationNumber }} (Bus #{{ bus.busId }})</option>
                  }
                </select>
              </div>

              <div class="form-group">
                <label class="form-label">Select Route</label>
                <select formControlName="routeId" class="form-control">
                  @for (route of routes(); track route.routeId) {
                    <option [value]="route.routeId">
                      Route #{{ route.routeId }}: {{ route.sourceCityName || 'Source' }} ➔ {{ route.destinationCityName || 'Dest' }}
                    </option>
                  }
                </select>
              </div>

              <div class="form-group">
                <label class="form-label">Driver User ID</label>
                <input type="number" formControlName="driverId" class="form-control" placeholder="e.g. 5" />
              </div>

              <div class="grid-2">
                <div class="form-group">
                  <label class="form-label">Departure Date & Time</label>
                  <input type="datetime-local" formControlName="departureDateTime" class="form-control" />
                </div>

                <div class="form-group">
                  <label class="form-label">Arrival Date & Time</label>
                  <input type="datetime-local" formControlName="arrivalDateTime" class="form-control" />
                </div>
              </div>

              <div class="modal-actions">
                <button type="button" (click)="showModal.set(false)" class="btn btn-secondary">Cancel</button>
                <button type="submit" [disabled]="scheduleForm.invalid" class="btn btn-primary">Create Schedule</button>
              </div>
            </form>
          </div>
        </div>
      }
    </div>
  `,
  styles: [`
    .flex-between { display: flex; justify-content: space-between; align-items: center; }
    .schedules-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(340px, 1fr)); gap: 1.5rem; }
    .schedule-card { display: flex; flex-direction: column; justify-content: space-between; }
    .card-header { display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 1rem; }
    .sched-id { display: block; font-weight: 800; font-size: 1.1rem; color: #fff; }
    .route-info { font-size: 0.85rem; color: var(--primary); font-weight: 700; }
    .card-body { background: rgba(15, 23, 42, 0.6); padding: 0.85rem; border-radius: 10px; margin-bottom: 1rem; }
    .info-row { display: flex; justify-content: space-between; font-size: 0.88rem; margin-bottom: 0.4rem; }
    .lbl { color: var(--text-muted); }
    .val { font-weight: 600; }
    .text-accent { color: var(--secondary); }
    .timing-block { display: flex; justify-content: space-between; background: rgba(0,0,0,0.2); padding: 0.6rem; border-radius: 8px; margin-top: 0.6rem; font-size: 0.8rem; }
    .t-lbl { display: block; color: var(--text-muted); text-transform: uppercase; font-size: 0.7rem; }
    .t-val { font-weight: 600; color: #fff; }
    .modal-actions { display: flex; justify-content: flex-end; gap: 1rem; margin-top: 1.5rem; }
    .close-btn { background: none; border: none; color: #fff; font-size: 1.5rem; cursor: pointer; }
    .loading-box, .empty-card { text-align: center; padding: 4rem; color: var(--text-muted); }
    .empty-icon { font-size: 3rem; margin-bottom: 1rem; }
  `]
})
export class ManageSchedulesComponent implements OnInit {
  private travelService = inject(TravelService);
  private fb = inject(FormBuilder);
  private toastService = inject(ToastService);

  schedules = signal<Schedule[]>([]);
  buses = signal<Bus[]>([]);
  routes = signal<RouteModel[]>([]);
  isLoading = signal(true);

  showModal = signal(false);

  scheduleForm = this.fb.group({
    busId: [1, Validators.required],
    routeId: [1, Validators.required],
    driverId: [5, Validators.required],
    departureDateTime: ['', Validators.required],
    arrivalDateTime: ['', Validators.required],
    scheduleStatus: ['Scheduled'],
  });

  ngOnInit() {
    this.travelService.getMyBuses().subscribe((b) => this.buses.set(b));
    this.travelService.getRoutes().subscribe((r) => this.routes.set(r));
    this.loadSchedules();
  }

  loadSchedules() {
    this.isLoading.set(true);
    this.travelService.getMySchedules().subscribe({
      next: (res) => {
        this.schedules.set(res);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }

  openScheduleModal() {
    this.showModal.set(true);
  }

  submitSchedule() {
    if (this.scheduleForm.invalid) return;

    this.travelService.createSchedule(this.scheduleForm.value as any).subscribe({
      next: () => {
        this.toastService.success('Schedule created successfully!');
        this.showModal.set(false);
        this.loadSchedules();
      },
    });
  }

  populateSeats(scheduleId: number) {
    this.travelService.createScheduleSeatsFromBus(scheduleId).subscribe({
      next: () => {
        this.toastService.success('Schedule seats generated from bus master seats!');
      },
    });
  }
}
