import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-register',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  template: `
    <div class="auth-page">
      <div class="glass-card auth-card">
        <div class="auth-header">
          <h2>Create Account</h2>
          <p>Join VoyaBus as a passenger to book tickets with ease</p>
        </div>

        <form [formGroup]="registerForm" (ngSubmit)="onSubmit()">
          <div class="form-group">
            <label class="form-label">Full Name</label>
            <input type="text" formControlName="name" class="form-control" placeholder="John Doe" />
            @if (f['name'].touched && f['name'].invalid) {
              <div class="form-error">Full name is required</div>
            }
          </div>

          <div class="grid-2">
            <div class="form-group">
              <label class="form-label">Email</label>
              <input type="email" formControlName="email" class="form-control" placeholder="john@example.com" />
              @if (f['email'].touched && f['email'].invalid) {
                <div class="form-error">Valid email required</div>
              }
            </div>

            <div class="form-group">
              <label class="form-label">Phone Number</label>
              <input type="text" formControlName="phone" class="form-control" placeholder="9876543210" />
            </div>
          </div>

          <div class="grid-2">
            <div class="form-group">
              <label class="form-label">Password</label>
              <input type="password" formControlName="password" class="form-control" placeholder="••••••••" />
              @if (f['password'].touched && f['password'].invalid) {
                <div class="form-error">Password min 6 chars</div>
              }
            </div>

            <div class="form-group">
              <label class="form-label">Confirm Password</label>
              <input type="password" formControlName="confirmPassword" class="form-control" placeholder="••••••••" />
              @if (f['confirmPassword'].touched && registerForm.hasError('passwordsMismatch')) {
                <div class="form-error">Passwords do not match</div>
              }
            </div>
          </div>

          <div class="grid-2">
            <div class="form-group">
              <label class="form-label">Gender</label>
              <select formControlName="gender" class="form-control">
                <option value="Male">Male</option>
                <option value="Female">Female</option>
                <option value="Other">Other</option>
              </select>
            </div>

            <div class="form-group">
              <label class="form-label">City / Address</label>
              <input type="text" formControlName="address" class="form-control" placeholder="Chennai" />
            </div>
          </div>

          <button type="submit" [disabled]="registerForm.invalid || isLoading()" class="btn btn-primary btn-block">
            @if (isLoading()) {
              <span>Registering...</span>
            } @else {
              <span>Create Account</span>
            }
          </button>
        </form>

        <div class="auth-footer">
          Already have an account? <a routerLink="/login">Sign In</a>
        </div>
      </div>
    </div>
  `,
  styles: [`
    .auth-page {
      display: flex;
      align-items: center;
      justify-content: center;
      min-height: calc(100vh - 80px);
      padding: 2rem 1rem;
    }
    .auth-card {
      max-width: 580px;
      width: 100%;
      padding: 2.5rem;
    }
    .auth-header {
      text-align: center;
      margin-bottom: 1.5rem;
    }
    .auth-header h2 {
      font-size: 1.75rem;
      font-weight: 800;
      color: #fff;
    }
    .auth-header p {
      color: var(--text-muted);
      font-size: 0.88rem;
      margin-top: 0.25rem;
    }
    .btn-block {
      width: 100%;
      margin-top: 1rem;
      padding: 0.85rem;
    }
    .auth-footer {
      text-align: center;
      margin-top: 1.5rem;
      font-size: 0.85rem;
      color: var(--text-muted);
    }
    .auth-footer a {
      color: var(--primary);
      text-decoration: none;
      font-weight: 600;
    }
  `]
})
export class RegisterComponent {
  private fb = inject(FormBuilder);
  private authService = inject(AuthService);
  private toastService = inject(ToastService);
  private router = inject(Router);

  isLoading = signal(false);

  registerForm = this.fb.group(
    {
      roleId: [2],
      name: ['', Validators.required],
      email: ['', [Validators.required, Validators.email]],
      phone: ['', [Validators.required]],
      password: ['', [Validators.required, Validators.minLength(6)]],
      confirmPassword: ['', Validators.required],
      gender: ['Male'],
      address: [''],
    },
    { validators: this.passwordMatchValidator }
  );

  get f() {
    return this.registerForm.controls;
  }

  passwordMatchValidator(form: any) {
    const pwd = form.get('password')?.value;
    const confirm = form.get('confirmPassword')?.value;
    return pwd === confirm ? null : { passwordsMismatch: true };
  }

  onSubmit() {
    if (this.registerForm.invalid) {
      this.registerForm.markAllAsTouched();
      return;
    }

    this.isLoading.set(true);
    this.authService.register(this.registerForm.value).subscribe({
      next: (res) => {
        this.isLoading.set(false);
        this.toastService.success('Registration successful! Please log in.');
        this.router.navigate(['/login']);
      },
      error: () => {
        this.isLoading.set(false);
      },
    });
  }
}
