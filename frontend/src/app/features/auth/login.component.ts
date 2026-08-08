import { Component, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { ToastService } from '../../core/services/toast.service';

@Component({
  selector: 'app-login',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule, RouterLink],
  template: `
    <div class="auth-page">
      <div class="glass-card auth-card">
        <div class="auth-header">
          <h2>Welcome Back</h2>
          <p>Log in to manage your travel bookings or bus operations</p>
        </div>

        <!-- Pre-fill Quick Demo Accounts -->
        <div class="demo-pills">
          <span class="demo-label">Quick Demo:</span>
          <button type="button" (click)="fillDemo('admin')" class="demo-btn admin">Admin</button>
          <button type="button" (click)="fillDemo('operator')" class="demo-btn operator">Operator</button>
          <button type="button" (click)="fillDemo('passenger')" class="demo-btn passenger">Passenger</button>
        </div>

        <form [formGroup]="loginForm" (ngSubmit)="onSubmit()">
          <div class="form-group">
            <label class="form-label">Email Address</label>
            <input
              type="email"
              formControlName="email"
              class="form-control"
              placeholder="name@example.com"
            />
            @if (loginForm.get('email')?.touched && loginForm.get('email')?.invalid) {
              <div class="form-error">Please enter a valid email</div>
            }
          </div>

          <div class="form-group">
            <label class="form-label">Password</label>
            <input
              type="password"
              formControlName="password"
              class="form-control"
              placeholder="••••••••"
            />
            @if (loginForm.get('password')?.touched && loginForm.get('password')?.invalid) {
              <div class="form-error">Password is required</div>
            }
          </div>

          <button type="submit" [disabled]="loginForm.invalid || isLoading()" class="btn btn-primary btn-block">
            @if (isLoading()) {
              <span>Logging in...</span>
            } @else {
              <span>Sign In</span>
            }
          </button>
        </form>

        <div class="auth-footer">
          Don't have an account? <a routerLink="/register">Register as Passenger</a>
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
      max-width: 440px;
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
    .demo-pills {
      display: flex;
      align-items: center;
      gap: 0.4rem;
      margin-bottom: 1.5rem;
      background: rgba(15, 23, 42, 0.6);
      padding: 0.5rem;
      border-radius: 10px;
      flex-wrap: wrap;
    }
    .demo-label {
      font-size: 0.75rem;
      color: var(--text-muted);
      font-weight: 600;
    }
    .demo-btn {
      border: none;
      padding: 0.25rem 0.6rem;
      border-radius: 6px;
      font-size: 0.72rem;
      font-weight: 700;
      cursor: pointer;
      transition: opacity 0.2s;
    }
    .demo-btn:hover { opacity: 0.85; }
    .demo-btn.admin { background: rgba(245, 158, 11, 0.2); color: #fbbf24; }
    .demo-btn.operator { background: rgba(59, 130, 246, 0.2); color: #60a5fa; }
    .demo-btn.passenger { background: rgba(16, 185, 129, 0.2); color: #34d399; }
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
export class LoginComponent {
  private fb = inject(FormBuilder);
  private authService = inject(AuthService);
  private toastService = inject(ToastService);
  private router = inject(Router);

  isLoading = signal(false);

  loginForm = this.fb.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', [Validators.required]],
  });

  fillDemo(type: 'admin' | 'operator' | 'passenger') {
    if (type === 'admin') {
      this.loginForm.patchValue({ email: 'admin@bus.com', password: 'Admin@123' });
    } else if (type === 'operator') {
      this.loginForm.patchValue({ email: 'kpn@bus.com', password: 'Operator@123' });
    } else if (type === 'passenger') {
      this.loginForm.patchValue({ email: 'saran@gmail.com', password: 'Passenger@123' });
    }
  }

  onSubmit() {
    if (this.loginForm.invalid) {
      this.loginForm.markAllAsTouched();
      return;
    }

    this.isLoading.set(true);
    const { email, password } = this.loginForm.value;

    this.authService.login({ email: email!, password: password! }).subscribe({
      next: (res) => {
        this.isLoading.set(false);
        if (res && res.user) {
          this.toastService.success(`Welcome back, ${res.user.name}!`);

          const roleId = Number(res.user.roleId);
          if (roleId === 1) {
            this.router.navigate(['/admin/dashboard']);
          } else if (roleId === 3) {
            this.router.navigate(['/operator/dashboard']);
          } else {
            this.router.navigate(['/schedules']);
          }
        }
      },
      error: () => {
        this.isLoading.set(false);
      },
    });
  }
}
