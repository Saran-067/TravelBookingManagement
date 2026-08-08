import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { TravelService } from '../../core/services/travel.service';
import { BusType } from '../../core/models/models';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-manage-bus-types',
  standalone: true,
  imports: [CommonModule, FormsModule],
  template: `
    <div class="page-container">
      <div class="page-header flex-between">
        <div>
          <h1 class="page-title">Master Bus Types</h1>
          <p class="page-subtitle">Configure bus vehicle classifications (AC Sleeper, Non AC Seater, Volvo, Multi-Axle)</p>
        </div>
        <button (click)="openAddModal()" class="btn btn-primary">
          + Add Bus Type
        </button>
      </div>

      @if (isLoading()) {
        <div class="loading-box">Loading bus types...</div>
      } @else {
        <div class="grid-3">
          @for (type of busTypes(); track type.busTypeId) {
            <div class="glass-card type-card">
              <div class="card-top">
                <span class="type-id">ID #{{ type.busTypeId }}</span>
                <span class="type-name">{{ type.busTypeName }}</span>
              </div>

              <div class="card-actions">
                <button (click)="openEditModal(type)" class="btn btn-secondary btn-sm">Edit</button>
                <button (click)="deleteType(type.busTypeId)" class="btn btn-danger btn-sm">Delete</button>
              </div>
            </div>
          }
        </div>
      }

      <!-- Modal -->
      @if (showModal()) {
        <div class="modal-overlay">
          <div class="modal-content">
            <div class="modal-header">
              <h3 class="modal-title">{{ isEdit() ? 'Edit Bus Type' : 'Add Bus Type' }}</h3>
              <button (click)="showModal.set(false)" class="close-btn">×</button>
            </div>

            <div class="form-group">
              <label class="form-label">Bus Type Name</label>
              <input type="text" [(ngModel)]="busTypeName" class="form-control" placeholder="AC Sleeper 2+1" />
            </div>

            <div class="modal-actions">
              <button (click)="showModal.set(false)" class="btn btn-secondary">Cancel</button>
              <button (click)="saveBusType()" [disabled]="!busTypeName" class="btn btn-primary">Save</button>
            </div>
          </div>
        </div>
      }
    </div>
  `,
  styles: [`
    .flex-between { display: flex; justify-content: space-between; align-items: center; }
    .type-card { display: flex; flex-direction: column; justify-content: space-between; height: 140px; }
    .type-id { font-size: 0.8rem; color: var(--text-muted); font-weight: 600; }
    .type-name { font-size: 1.25rem; font-weight: 800; color: #fff; display: block; margin-top: 0.2rem; }
    .card-actions { display: flex; gap: 0.5rem; justify-content: flex-end; }
    .modal-actions { display: flex; justify-content: flex-end; gap: 1rem; margin-top: 1.5rem; }
    .close-btn { background: none; border: none; color: #fff; font-size: 1.5rem; cursor: pointer; }
    .loading-box { text-align: center; padding: 4rem; color: var(--text-muted); }
  `]
})
export class ManageBusTypesComponent implements OnInit {
  private travelService = inject(TravelService);
  private toastService = inject(ToastService);

  busTypes = signal<BusType[]>([]);
  isLoading = signal(true);

  showModal = signal(false);
  isEdit = signal(false);
  editingId = 0;
  busTypeName = '';

  ngOnInit() {
    this.loadBusTypes();
  }

  loadBusTypes() {
    this.isLoading.set(true);
    this.travelService.getBusTypes().subscribe({
      next: (res) => {
        this.busTypes.set(res);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }

  openAddModal() {
    this.isEdit.set(false);
    this.editingId = 0;
    this.busTypeName = '';
    this.showModal.set(true);
  }

  openEditModal(type: BusType) {
    this.isEdit.set(true);
    this.editingId = type.busTypeId;
    this.busTypeName = type.busTypeName;
    this.showModal.set(true);
  }

  saveBusType() {
    if (!this.busTypeName) return;

    if (this.isEdit()) {
      this.travelService.updateBusType(this.editingId, { busTypeName: this.busTypeName }).subscribe({
        next: () => {
          this.toastService.success('Bus type updated.');
          this.showModal.set(false);
          this.loadBusTypes();
        },
      });
    } else {
      this.travelService.createBusType({ busTypeName: this.busTypeName }).subscribe({
        next: () => {
          this.toastService.success('Bus type created.');
          this.showModal.set(false);
          this.loadBusTypes();
        },
      });
    }
  }

  deleteType(id: number) {
    if (confirm('Delete this bus type?')) {
      this.travelService.deleteBusType(id).subscribe({
        next: () => {
          this.toastService.success('Bus type deleted.');
          this.loadBusTypes();
        },
      });
    }
  }
}
