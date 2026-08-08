import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { TravelService } from '../../core/services/travel.service';
import { RouteModel, City } from '../../core/models/models';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-manage-routes',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  template: `
    <div class="page-container">
      <div class="page-header flex-between">
        <div>
          <h1 class="page-title">Bus Route Management</h1>
          <p class="page-subtitle">Configure source & destination cities, distance, duration, and status</p>
        </div>
        <button (click)="openCreateModal()" class="btn btn-primary">
          + Create New Route
        </button>
      </div>

      @if (isLoading()) {
        <div class="loading-box">Loading travel routes...</div>
      } @else if (routes().length === 0) {
        <div class="glass-card empty-card">
          <div class="empty-icon">🗺️</div>
          <h3>No Routes Configured</h3>
          <p>Create a route connecting source and destination cities.</p>
        </div>
      } @else {
        <div class="routes-grid">
          @for (route of routes(); track route.routeId) {
            <div class="glass-card route-card">
              <div class="card-header">
                <div>
                  <span class="route-id">Route #{{ route.routeId }}</span>
                  <div class="city-flow">
                    <span class="city-tag source">{{ route.sourceCityName || 'City #' + route.sourceCityId }}</span>
                    <span class="arrow">➔</span>
                    <span class="city-tag dest">{{ route.destinationCityName || 'City #' + route.destinationCityId }}</span>
                  </div>
                </div>
                <span class="status-badge" [class.active]="route.status === 'Active'">
                  {{ route.status || 'Active' }}
                </span>
              </div>

              <div class="card-details">
                <div class="detail-row">
                  <span class="lbl">Distance:</span>
                  <span class="val">{{ route.distance }} KM</span>
                </div>
                <div class="detail-row">
                  <span class="lbl">Est. Duration:</span>
                  <span class="val">{{ route.estimatedDuration || '6 hrs' }}</span>
                </div>
              </div>

              <div class="card-actions">
                <button (click)="openEditModal(route)" class="btn btn-secondary btn-sm">Edit Route</button>
                <button (click)="deleteRoute(route)" class="btn btn-danger btn-sm">Delete</button>
              </div>
            </div>
          }
        </div>
      }

      <!-- Route Modal -->
      @if (showModal()) {
        <div class="modal-overlay">
          <div class="modal-content">
            <div class="modal-header">
              <h3 class="modal-title">{{ isEditing() ? 'Edit Route' : 'Create New Route' }}</h3>
              <button (click)="showModal.set(false)" class="close-btn">×</button>
            </div>

            <form [formGroup]="routeForm" (ngSubmit)="onSubmit()">
              <div class="grid-2">
                <div class="form-group">
                  <label class="form-label">Source City</label>
                  <select formControlName="sourceCityId" class="form-control">
                    @for (city of cities(); track city.cityId) {
                      <option [value]="city.cityId">{{ city.cityName }}</option>
                    }
                  </select>
                </div>

                <div class="form-group">
                  <label class="form-label">Destination City</label>
                  <select formControlName="destinationCityId" class="form-control">
                    @for (city of cities(); track city.cityId) {
                      <option [value]="city.cityId">{{ city.cityName }}</option>
                    }
                  </select>
                </div>
              </div>

              <div class="grid-2">
                <div class="form-group">
                  <label class="form-label">Distance (in KM)</label>
                  <input type="number" formControlName="distance" class="form-control" placeholder="e.g. 350" />
                </div>

                <div class="form-group">
                  <label class="form-label">Estimated Duration</label>
                  <input type="text" formControlName="estimatedDuration" class="form-control" placeholder="e.g. 06:30:00" />
                </div>
              </div>

              <div class="form-group">
                <label class="form-label">Route Status</label>
                <select formControlName="status" class="form-control">
                  <option value="Active">Active</option>
                  <option value="Inactive">Inactive</option>
                </select>
              </div>

              <div class="modal-actions">
                <button type="button" (click)="showModal.set(false)" class="btn btn-secondary">Cancel</button>
                <button type="submit" [disabled]="routeForm.invalid" class="btn btn-primary">
                  {{ isEditing() ? 'Update Route' : 'Create Route' }}
                </button>
              </div>
            </form>
          </div>
        </div>
      }
    </div>
  `,
  styles: [`
    .flex-between { display: flex; justify-content: space-between; align-items: center; }
    .routes-grid { display: grid; grid-template-columns: repeat(auto-fit, minmax(320px, 1fr)); gap: 1.5rem; }
    .route-card { display: flex; flex-direction: column; justify-content: space-between; }
    .card-header { display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 1rem; }
    .route-id { font-size: 0.8rem; color: var(--text-muted); text-transform: uppercase; font-weight: 700; }
    .city-flow { display: flex; align-items: center; gap: 0.5rem; margin-top: 0.25rem; }
    .city-tag { font-size: 1.1rem; font-weight: 800; color: #fff; }
    .arrow { color: var(--primary); font-weight: 800; }
    .status-badge { font-size: 0.75rem; font-weight: 700; padding: 0.2rem 0.6rem; border-radius: 6px; background: rgba(239, 68, 68, 0.2); color: #ef4444; }
    .status-badge.active { background: rgba(16, 185, 129, 0.2); color: #34d399; }
    .card-details { background: rgba(15, 23, 42, 0.6); padding: 0.85rem; border-radius: 10px; margin-bottom: 1rem; }
    .detail-row { display: flex; justify-content: space-between; font-size: 0.88rem; margin-bottom: 0.4rem; }
    .detail-row:last-child { margin-bottom: 0; }
    .lbl { color: var(--text-muted); }
    .val { font-weight: 600; color: #fff; }
    .card-actions { display: flex; gap: 0.5rem; }
    .modal-actions { display: flex; justify-content: flex-end; gap: 1rem; margin-top: 1.5rem; }
    .close-btn { background: none; border: none; color: #fff; font-size: 1.5rem; cursor: pointer; }
    .loading-box, .empty-card { text-align: center; padding: 4rem; color: var(--text-muted); }
    .empty-icon { font-size: 3rem; margin-bottom: 1rem; }
  `]
})
export class ManageRoutesComponent implements OnInit {
  private travelService = inject(TravelService);
  private fb = inject(FormBuilder);
  private toastService = inject(ToastService);

  routes = signal<RouteModel[]>([]);
  cities = signal<City[]>([]);
  isLoading = signal(true);
  showModal = signal(false);
  isEditing = signal(false);
  activeRouteId = signal<number | null>(null);

  routeForm = this.fb.group({
    sourceCityId: [0, Validators.required],
    destinationCityId: [0, Validators.required],
    distance: [350, [Validators.required, Validators.min(1)]],
    estimatedDuration: ['06:30:00', Validators.required],
    status: ['Active', Validators.required],
  });

  ngOnInit() {
    this.travelService.getCities().subscribe((c) => {
      this.cities.set(c);
      if (c.length >= 2) {
        this.routeForm.patchValue({ sourceCityId: c[0].cityId, destinationCityId: c[1].cityId });
      } else if (c.length === 1) {
        this.routeForm.patchValue({ sourceCityId: c[0].cityId, destinationCityId: c[0].cityId });
      }
    });

    this.loadRoutes();
  }

  loadRoutes() {
    this.isLoading.set(true);
    this.travelService.getRoutes().subscribe({
      next: (res) => {
        this.routes.set(res);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }

  openCreateModal() {
    this.isEditing.set(false);
    this.activeRouteId.set(null);
    const c = this.cities();
    const src = c.length > 0 ? c[0].cityId : 1;
    const dest = c.length > 1 ? c[1].cityId : src;
    this.routeForm.reset({ sourceCityId: src, destinationCityId: dest, distance: 350, estimatedDuration: '06:30:00', status: 'Active' });
    this.showModal.set(true);
  }

  openEditModal(route: RouteModel) {
    this.isEditing.set(true);
    this.activeRouteId.set(route.routeId);
    this.routeForm.patchValue({
      sourceCityId: route.sourceCityId,
      destinationCityId: route.destinationCityId,
      distance: route.distance,
      estimatedDuration: route.estimatedDuration || '06:30:00',
      status: route.status || 'Active',
    });
    this.showModal.set(true);
  }

  onSubmit() {
    if (this.routeForm.invalid) return;

    const payload = {
      sourceCityId: Number(this.routeForm.value.sourceCityId),
      destinationCityId: Number(this.routeForm.value.destinationCityId),
      distance: Number(this.routeForm.value.distance),
      estimatedDuration: this.routeForm.value.estimatedDuration!,
      status: this.routeForm.value.status!,
    };

    if (this.isEditing() && this.activeRouteId()) {
      this.travelService.updateRoute(this.activeRouteId()!, payload).subscribe({
        next: () => {
          this.toastService.success('Route updated successfully!');
          this.showModal.set(false);
          this.loadRoutes();
        },
      });
    } else {
      this.travelService.createRoute(payload).subscribe({
        next: () => {
          this.toastService.success('Route created successfully!');
          this.showModal.set(false);
          this.loadRoutes();
        },
      });
    }
  }

  deleteRoute(route: RouteModel) {
    if (confirm(`Are you sure you want to delete Route #${route.routeId}?`)) {
      this.travelService.deleteRoute(route.routeId).subscribe({
        next: () => {
          this.toastService.success('Route deleted successfully.');
          this.loadRoutes();
        },
      });
    }
  }
}
