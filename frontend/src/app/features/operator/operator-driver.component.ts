import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { TravelService } from '../../core/services/travel.service';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-operator-driver',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  template: `
    <div class="page-container">
      <div class="glass-card form-card">
        <div class="page-header">
          <h1 class="page-title">Register Driver Account</h1>
          <p class="page-subtitle">Create login credentials for bus drivers to assign them to trip schedules</p>
        </div>

        <form [formGroup]="driverForm" (ngSubmit)="onSubmit()">
          <div class="form-group">
            <label class="form-label">Driver Full Name</label>
            <input type="text" formControlName="name" class="form-control" placeholder="Ramesh Driver" />
            @if (f['name'].touched && f['name'].invalid) {
              <div class="form-error">Driver name is required</div>
            }
          </div>

          <div class="grid-2">
            <div class="form-group">
              <label class="form-label">Driver Email</label>
              <input type="email" formControlName="email" class="form-control" placeholder="ramesh@bus.com" />
              @if (f['email'].touched && f['email'].invalid) {
                <div class="form-error">Valid email required</div>
              }
            </div>

            <div class="form-group">
              <label class="form-label">Phone Number</label>
              <input type="text" formControlName="phone" class="form-control" placeholder="9345678901" />
            </div>
          </div>

          <div class="grid-2">
            <div class="form-group">
              <label class="form-label">Temporary Password</label>
              <input type="password" formControlName="password" class="form-control" placeholder="Driver@123" />
            </div>

            <div class="form-group">
              <label class="form-label">Gender</label>
              <select formControlName="gender" class="form-control">
                <option value="Male">Male</option>
                <option value="Female">Female</option>
              </select>
            </div>
          </div>

          <div class="form-group">
            <label class="form-label">Address</label>
            <input type="text" formControlName="address" class="form-control" placeholder="City / Address" />
          </div>

          <button type="submit" [disabled]="driverForm.invalid || isLoading()" class="btn btn-primary btn-block">
            @if (isLoading()) {
              <span>Creating Account...</span>
            } @else {
              <span>Register Driver</span>
            }
          </button>
        </form>
      </div>
    </div>
  `,
  styles: [`
    .form-card { max-width: 600px; margin: 0 auto; padding: 2.5rem; }
    .btn-block { width: 100%; margin-top: 1rem; padding: 0.85rem; }
  `]
})
export class OperatorDriverComponent {
  private fb = inject(FormBuilder);
  private travelService = inject(TravelService);
  private toastService = inject(ToastService);
  private router = inject(Router);

  isLoading = signal(false);

  driverForm = this.fb.group({
    name: ['', Validators.required],
    email: ['', [Validators.required, Validators.email]],
    phone: ['', Validators.required],
    password: ['Driver@123', [Validators.required, Validators.minLength(6)]],
    gender: ['Male'],
    address: ['Vellore'],
  });

  get f() {
    return this.driverForm.controls;
  }

  onSubmit() {
    if (this.driverForm.invalid) return;

    this.isLoading.set(true);
    this.travelService.createDriverUser(this.driverForm.value).subscribe({
      next: (user) => {
        this.isLoading.set(false);
        this.toastService.success(`Driver account #${user.userId} created for ${user.name}!`);
        this.router.navigate(['/operator/dashboard']);
      },
      error: () => this.isLoading.set(false),
    });
  }
}
