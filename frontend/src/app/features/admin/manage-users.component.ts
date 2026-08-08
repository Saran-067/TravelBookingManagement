import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { TravelService } from '../../core/services/travel.service';
import { User } from '../../core/models/models';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-manage-users',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  template: `
    <div class="page-container">
      <div class="page-header flex-between">
        <div>
          <h1 class="page-title">User & Operator Management</h1>
          <p class="page-subtitle">View system users, toggle status, and create new Bus Operator accounts</p>
        </div>
        <button (click)="openCreateOperatorModal()" class="btn btn-primary">
          + Add Bus Operator
        </button>
      </div>

      @if (isLoading()) {
        <div class="loading-box">Loading user accounts...</div>
      } @else {
        <div class="table-wrapper glass-card">
          <table class="custom-table">
            <thead>
              <tr>
                <th>User ID</th>
                <th>Full Name / Org</th>
                <th>Email</th>
                <th>Role</th>
                <th>Phone</th>
                <th>City / Address</th>
                <th>Status</th>
                <th>Action</th>
              </tr>
            </thead>
            <tbody>
              @for (user of users(); track user.userId) {
                <tr>
                  <td>#{{ user.userId }}</td>
                  <td><span class="user-name">{{ user.name }}</span></td>
                  <td>{{ user.email }}</td>
                  <td>
                    <span class="role-pill" [ngClass]="getRoleClass(user.roleId)">
                      {{ getRoleName(user.roleId) }}
                    </span>
                  </td>
                  <td>{{ user.phone || '-' }}</td>
                  <td>{{ user.address || '-' }}</td>
                  <td>
                    <span class="status-indicator" [class.active]="user.isActive">
                      {{ user.isActive ? 'Active' : 'Disabled' }}
                    </span>
                  </td>
                  <td>
                    <button (click)="toggleActive(user)" class="btn btn-secondary btn-sm">
                      {{ user.isActive ? 'Disable' : 'Enable' }}
                    </button>
                  </td>
                </tr>
              }
            </tbody>
          </table>
        </div>
      }

      <!-- Create Bus Operator Modal -->
      @if (showModal()) {
        <div class="modal-overlay">
          <div class="modal-content">
            <div class="modal-header">
              <h3 class="modal-title">Create Bus Operator Account</h3>
              <button (click)="showModal.set(false)" class="close-btn">×</button>
            </div>

            <form [formGroup]="operatorForm" (ngSubmit)="submitCreateOperator()">
              <div class="form-group">
                <label class="form-label">Operator Organization Name</label>
                <input type="text" formControlName="name" class="form-control" placeholder="KPN Travels" />
              </div>

              <div class="grid-2">
                <div class="form-group">
                  <label class="form-label">Email Address</label>
                  <input type="email" formControlName="email" class="form-control" placeholder="kpn@bus.com" />
                </div>

                <div class="form-group">
                  <label class="form-label">Phone Number</label>
                  <input type="text" formControlName="phone" class="form-control" placeholder="9000000001" />
                </div>
              </div>

              <div class="form-group">
                <label class="form-label">Password</label>
                <input type="password" formControlName="password" class="form-control" placeholder="Operator@123" />
              </div>

              <div class="form-group">
                <label class="form-label">Headquarters / Address</label>
                <input type="text" formControlName="address" class="form-control" placeholder="Chennai" />
              </div>

              <div class="modal-actions">
                <button type="button" (click)="showModal.set(false)" class="btn btn-secondary">Cancel</button>
                <button type="submit" [disabled]="operatorForm.invalid" class="btn btn-primary">Create Operator</button>
              </div>
            </form>
          </div>
        </div>
      }
    </div>
  `,
  styles: [`
    .flex-between { display: flex; justify-content: space-between; align-items: center; }
    .user-name { font-weight: 700; color: #fff; }
    .role-pill { font-size: 0.75rem; font-weight: 700; padding: 0.25rem 0.6rem; border-radius: 6px; text-transform: uppercase; }
    .role-pill.admin { background: rgba(245, 158, 11, 0.2); color: #fbbf24; }
    .role-pill.operator { background: rgba(59, 130, 246, 0.2); color: #60a5fa; }
    .role-pill.passenger { background: rgba(16, 185, 129, 0.2); color: #34d399; }
    .role-pill.driver { background: rgba(139, 92, 246, 0.2); color: #a78bfa; }
    .status-indicator { font-size: 0.8rem; font-weight: 600; color: #ef4444; }
    .status-indicator.active { color: #10b981; }
    .modal-actions { display: flex; justify-content: flex-end; gap: 1rem; margin-top: 1.5rem; }
    .close-btn { background: none; border: none; color: #fff; font-size: 1.5rem; cursor: pointer; }
    .loading-box { text-align: center; padding: 4rem; color: var(--text-muted); }
  `]
})
export class ManageUsersComponent implements OnInit {
  private travelService = inject(TravelService);
  private fb = inject(FormBuilder);
  private toastService = inject(ToastService);

  users = signal<User[]>([]);
  isLoading = signal(true);
  showModal = signal(false);

  operatorForm = this.fb.group({
    name: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    phone: ['', Validators.required],
    password: ['Operator@123', [Validators.required, Validators.minLength(6)]],
    gender: [null],
    address: ['Chennai'],
  });

  ngOnInit() {
    this.loadUsers();
  }

  loadUsers() {
    this.isLoading.set(true);
    this.travelService.getAllUsers().subscribe({
      next: (res) => {
        this.users.set(res);
        this.isLoading.set(false);
      },
      error: () => this.isLoading.set(false),
    });
  }

  getRoleName(roleId: number): string {
    const r = Number(roleId);
    if (r === 1) return 'Admin';
    if (r === 2) return 'Passenger';
    if (r === 3) return 'BusOperator';
    if (r === 4) return 'Driver';
    return 'User';
  }

  getRoleClass(roleId: number): string {
    const r = Number(roleId);
    if (r === 1) return 'admin';
    if (r === 2) return 'passenger';
    if (r === 3) return 'operator';
    if (r === 4) return 'driver';
    return '';
  }

  toggleActive(user: User) {
    this.travelService.toggleUserActiveStatus(user.userId).subscribe({
      next: () => {
        this.toastService.success(`User #${user.userId} status updated.`);
        this.loadUsers();
      },
    });
  }

  openCreateOperatorModal() {
    this.operatorForm.reset({ password: 'Operator@123', gender: null, address: 'Chennai' });
    this.showModal.set(true);
  }

  submitCreateOperator() {
    if (this.operatorForm.invalid) return;

    this.travelService.createBusOperatorUser(this.operatorForm.value).subscribe({
      next: (user) => {
        this.toastService.success(`Bus Operator account #${user.userId} created for ${user.name}!`);
        this.showModal.set(false);
        this.loadUsers();
      },
    });
  }
}
