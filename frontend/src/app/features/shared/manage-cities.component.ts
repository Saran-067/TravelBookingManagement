import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { TravelService } from '../../core/services/travel.service';
import { City } from '../../core/models/models';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-manage-cities',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  template: `
    <div class="page-container">
      <div class="page-header flex-between">
        <div>
          <h1 class="page-title">City Management</h1>
          <p class="page-subtitle">Add and manage cities available for bus routes & schedules</p>
        </div>
        <button (click)="openCreateModal()" class="btn btn-primary">
          + Add New City
        </button>
      </div>

      @if (isLoading()) {
        <div class="loading-box">Loading cities...</div>
      } @else if (cities().length === 0) {
        <div class="glass-card empty-card">
          <div class="empty-icon">🏙️</div>
          <h3>No Cities Configured</h3>
          <p>Add a city to start building travel routes.</p>
        </div>
      } @else {
        <div class="table-wrapper glass-card">
          <table class="custom-table">
            <thead>
              <tr>
                <th>City ID</th>
                <th>City Name</th>
                <th>State</th>
                <th>Actions</th>
              </tr>
            </thead>
            <tbody>
              @for (city of cities(); track city.cityId) {
                <tr>
                  <td>#{{ city.cityId }}</td>
                  <td><span class="font-bold text-white">{{ city.cityName }}</span></td>
                  <td>{{ city.state || 'N/A' }}</td>
                  <td class="action-cell">
                    <button (click)="openEditModal(city)" class="btn btn-secondary btn-sm">Edit</button>
                    <button (click)="deleteCity(city)" class="btn btn-danger btn-sm">Delete</button>
                  </td>
                </tr>
              }
            </tbody>
          </table>
        </div>
      }

      <!-- City Modal -->
      @if (showModal()) {
        <div class="modal-overlay">
          <div class="modal-content">
            <div class="modal-header">
              <h3 class="modal-title">{{ isEditing() ? 'Edit City' : 'Add New City' }}</h3>
              <button (click)="showModal.set(false)" class="close-btn">×</button>
            </div>

            <form [formGroup]="cityForm" (ngSubmit)="onSubmit()">
              <div class="form-group">
                <label class="form-label">City Name</label>
                <input type="text" formControlName="cityName" class="form-control" placeholder="e.g. Chennai, Bangalore, Hyderabad" />
                @if (cityForm.get('cityName')?.touched && cityForm.get('cityName')?.invalid) {
                  <div class="form-error">City Name is required</div>
                }
              </div>

              <div class="form-group">
                <label class="form-label">State Name</label>
                <input type="text" formControlName="state" class="form-control" placeholder="e.g. Tamil Nadu, Karnataka" />
              </div>

              <div class="modal-actions">
                <button type="button" (click)="showModal.set(false)" class="btn btn-secondary">Cancel</button>
                <button type="submit" [disabled]="cityForm.invalid" class="btn btn-primary">
                  {{ isEditing() ? 'Update City' : 'Create City' }}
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
    .font-bold { font-weight: 700; }
    .text-white { color: #fff; }
    .action-cell { display: flex; gap: 0.5rem; }
    .modal-actions { display: flex; justify-content: flex-end; gap: 1rem; margin-top: 1.5rem; }
    .close-btn { background: none; border: none; color: #fff; font-size: 1.5rem; cursor: pointer; }
    .loading-box, .empty-card { text-align: center; padding: 4rem; color: var(--text-muted); }
    .empty-icon { font-size: 3rem; margin-bottom: 1rem; }
  `]
})
export class ManageCitiesComponent implements OnInit {
  private travelService = inject(TravelService);
  private fb = inject(FormBuilder);
  private toastService = inject(ToastService);

  cities = signal<City[]>([]);
  isLoading = signal(true);
  showModal = signal(false);
  isEditing = signal(false);
  activeCityId = signal<number | null>(null);

  cityForm = this.fb.group({
    cityName: ['', Validators.required],
    state: ['Tamil Nadu'],
  });

  ngOnInit() {
    this.loadCities();
  }

  loadCities() {
    this.isLoading.set(true);
    this.travelService.getCities().subscribe({
      next: (res) => {
        this.cities.set(res);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }

  openCreateModal() {
    this.isEditing.set(false);
    this.activeCityId.set(null);
    this.cityForm.reset({ cityName: '', state: 'Tamil Nadu' });
    this.showModal.set(true);
  }

  openEditModal(city: City) {
    this.isEditing.set(true);
    this.activeCityId.set(city.cityId);
    this.cityForm.patchValue({ cityName: city.cityName, state: city.state || '' });
    this.showModal.set(true);
  }

  onSubmit() {
    if (this.cityForm.invalid) return;

    const payload = {
      cityName: this.cityForm.value.cityName!,
      state: this.cityForm.value.state || '',
    };

    if (this.isEditing() && this.activeCityId()) {
      this.travelService.updateCity(this.activeCityId()!, payload).subscribe({
        next: () => {
          this.toastService.success('City updated successfully!');
          this.showModal.set(false);
          this.loadCities();
        },
      });
    } else {
      this.travelService.createCity(payload).subscribe({
        next: () => {
          this.toastService.success('City created successfully!');
          this.showModal.set(false);
          this.loadCities();
        },
      });
    }
  }

  deleteCity(city: City) {
    if (confirm(`Are you sure you want to delete city "${city.cityName}"?`)) {
      this.travelService.deleteCity(city.cityId).subscribe({
        next: () => {
          this.toastService.success('City deleted successfully.');
          this.loadCities();
        },
      });
    }
  }
}
