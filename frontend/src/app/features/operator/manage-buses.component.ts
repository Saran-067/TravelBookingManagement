import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators, FormsModule } from '@angular/forms';
import { TravelService } from '../../core/services/travel.service';
import { Bus, BusType } from '../../core/models/models';
import { StatusBadgeComponent } from '../../shared/components/status-badge.component';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-manage-buses',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, FormsModule, StatusBadgeComponent],
  template: `
    <div class="page-container">
      <div class="page-header flex-between">
        <div>
          <h1 class="page-title">Manage Fleet Buses</h1>
          <p class="page-subtitle">View your registered buses and configure physical seat layouts</p>
        </div>
        <button (click)="openAddBusModal()" class="btn btn-primary">
          + Add New Bus
        </button>
      </div>

      @if (isLoading()) {
        <div class="loading-box">Loading fleet buses...</div>
      } @else if (buses().length === 0) {
        <div class="glass-card empty-card">
          <div class="empty-icon">🚍</div>
          <h3>No Buses Found</h3>
          <p>Add your first bus to start scheduling trips.</p>
        </div>
      } @else {
        <div class="grid-3">
          @for (bus of buses(); track bus.busId) {
            <div class="glass-card bus-card">
              <div class="card-header">
                <div>
                  <span class="reg-num">{{ bus.registrationNumber }}</span>
                  <span class="bus-type">{{ bus.busTypeName || 'AC Sleeper' }}</span>
                </div>
                <app-status-badge [status]="bus.status"></app-status-badge>
              </div>

              <div class="card-body">
                <div class="info-row">
                  <span class="lbl">Bus ID:</span>
                  <span class="val">#{{ bus.busId }}</span>
                </div>
                <div class="info-row">
                  <span class="lbl">Total Capacity:</span>
                  <span class="val text-primary font-bold">{{ bus.totalSeat }} Seats</span>
                </div>
              </div>

              <div class="card-actions">
                <button (click)="openAddSeatModal(bus)" class="btn btn-secondary btn-sm">
                  💺 Add Master Seat
                </button>
              </div>
            </div>
          }
        </div>
      }

      <!-- Add Bus Modal -->
      @if (showBusModal()) {
        <div class="modal-overlay">
          <div class="modal-content">
            <div class="modal-header">
              <h3 class="modal-title">Register New Bus</h3>
              <button (click)="showBusModal.set(false)" class="close-btn">×</button>
            </div>

            <form [formGroup]="busForm" (ngSubmit)="submitAddBus()">
              <div class="form-group">
                <label class="form-label">Registration Number</label>
                <input type="text" formControlName="registrationNumber" class="form-control" placeholder="TN01AB4567" />
              </div>

              <div class="form-group">
                <label class="form-label">Bus Type</label>
                <select formControlName="busTypeId" class="form-control">
                  @for (type of busTypes(); track type.busTypeId) {
                    <option [value]="type.busTypeId">{{ type.busTypeName }}</option>
                  }
                </select>
              </div>

              <div class="form-group">
                <label class="form-label">Total Seats Capacity</label>
                <input type="number" formControlName="totalSeat" class="form-control" placeholder="40" />
              </div>

              <div class="form-group">
                <label class="form-label">Status</label>
                <select formControlName="status" class="form-control">
                  <option value="Available">Available</option>
                  <option value="Maintenance">Maintenance</option>
                </select>
              </div>

              <div class="modal-actions">
                <button type="button" (click)="showBusModal.set(false)" class="btn btn-secondary">Cancel</button>
                <button type="submit" [disabled]="busForm.invalid" class="btn btn-primary">Save Bus</button>
              </div>
            </form>
          </div>
        </div>
      }

      <!-- Add Master Seat Modal -->
      @if (showSeatModal()) {
        <div class="modal-overlay">
          <div class="modal-content">
            <div class="modal-header">
              <h3 class="modal-title">Add Master Seat to Bus #{{ selectedBus()?.busId }}</h3>
              <button (click)="showSeatModal.set(false)" class="close-btn">×</button>
            </div>

            <form [formGroup]="seatForm" (ngSubmit)="submitAddSeat()">
              <div class="form-group">
                <label class="form-label">Seat Number</label>
                <input type="text" formControlName="seatNumber" class="form-control" placeholder="A1, A2, B1..." />
              </div>

              <div class="form-group">
                <label class="form-label">Seat Type</label>
                <select formControlName="seatType" class="form-control">
                  <option value="Seater">Seater</option>
                  <option value="Sleeper">Sleeper</option>
                </select>
              </div>

              <div class="form-group">
                <label class="form-label">Default Base Fare (₹)</label>
                <input type="number" formControlName="fare" class="form-control" placeholder="1200" />
              </div>

              <div class="modal-actions">
                <button type="button" (click)="showSeatModal.set(false)" class="btn btn-secondary">Cancel</button>
                <button type="submit" [disabled]="seatForm.invalid" class="btn btn-primary">Add Seat</button>
              </div>
            </form>
          </div>
        </div>
      }
    </div>
  `,
  styles: [`
    .flex-between { display: flex; justify-content: space-between; align-items: center; }
    .bus-card { display: flex; flex-direction: column; justify-content: space-between; }
    .card-header { display: flex; justify-content: space-between; align-items: flex-start; margin-bottom: 1rem; }
    .reg-num { font-size: 1.15rem; font-weight: 800; color: #fff; display: block; }
    .bus-type { font-size: 0.8rem; color: var(--secondary); font-weight: 600; }
    .card-body { background: rgba(15, 23, 42, 0.6); padding: 0.85rem; border-radius: 10px; margin-bottom: 1rem; }
    .info-row { display: flex; justify-content: space-between; font-size: 0.88rem; margin-bottom: 0.4rem; }
    .info-row:last-child { margin-bottom: 0; }
    .lbl { color: var(--text-muted); }
    .val { font-weight: 600; }
    .text-primary { color: var(--primary); }
    .font-bold { font-weight: 700; }
    .card-actions { display: flex; gap: 0.5rem; }
    .modal-actions { display: flex; justify-content: flex-end; gap: 1rem; margin-top: 1.5rem; }
    .close-btn { background: none; border: none; color: #fff; font-size: 1.5rem; cursor: pointer; }
    .loading-box, .empty-card { text-align: center; padding: 4rem; color: var(--text-muted); }
    .empty-icon { font-size: 3rem; margin-bottom: 1rem; }
  `]
})
export class ManageBusesComponent implements OnInit {
  private travelService = inject(TravelService);
  private fb = inject(FormBuilder);
  private toastService = inject(ToastService);

  buses = signal<Bus[]>([]);
  busTypes = signal<BusType[]>([]);
  isLoading = signal(true);

  showBusModal = signal(false);
  showSeatModal = signal(false);
  selectedBus = signal<Bus | null>(null);

  busForm = this.fb.group({
    registrationNumber: ['', Validators.required],
    busTypeId: [1, Validators.required],
    totalSeat: [40, [Validators.required, Validators.min(1)]],
    status: ['Available', Validators.required],
  });

  seatForm = this.fb.group({
    seatNumber: ['', Validators.required],
    seatType: ['Seater', Validators.required],
    seatStatus: ['Available'],
    fare: [1000, [Validators.required, Validators.min(1)]],
  });

  ngOnInit() {
    this.travelService.getBusTypes().subscribe((bt) => this.busTypes.set(bt));
    this.loadBuses();
  }

  loadBuses() {
    this.isLoading.set(true);
    this.travelService.getMyBuses().subscribe({
      next: (res) => {
        this.buses.set(res);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }

  openAddBusModal() {
    this.busForm.reset({ busTypeId: 1, totalSeat: 40, status: 'Available' });
    this.showBusModal.set(true);
  }

  submitAddBus() {
    if (this.busForm.invalid) return;

    this.travelService.createBus(this.busForm.value as any).subscribe({
      next: () => {
        this.toastService.success('Bus registered successfully!');
        this.showBusModal.set(false);
        this.loadBuses();
      },
    });
  }

  openAddSeatModal(bus: Bus) {
    this.selectedBus.set(bus);
    this.seatForm.reset({ seatType: 'Seater', seatStatus: 'Available', fare: 1200 });
    this.showSeatModal.set(true);
  }

  submitAddSeat() {
    const bus = this.selectedBus();
    if (!bus || this.seatForm.invalid) return;

    const payload = {
      busId: bus.busId,
      ...this.seatForm.value,
    };

    this.travelService.createMasterSeat(payload as any).subscribe({
      next: () => {
        this.toastService.success(`Master seat ${payload.seatNumber} created!`);
        this.showSeatModal.set(false);
      },
    });
  }
}
