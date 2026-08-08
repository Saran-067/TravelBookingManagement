import { Component, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { Router, RouterLink, RouterLinkActive } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';

@Component({
  selector: 'app-navbar',
  standalone: true,
  imports: [CommonModule, RouterLink, RouterLinkActive],
  template: `
    <nav class="navbar">
      <div class="nav-container">
        <!-- Brand Logo -->
        <a routerLink="/" class="brand">
          <div class="brand-icon">🚌</div>
          <span class="brand-name">Voya<span class="brand-highlight">Bus</span></span>
        </a>

        <!-- Nav Links -->
        <div class="nav-links">
          <a routerLink="/schedules" routerLinkActive="active" class="nav-item">
            <span class="nav-icon">🔍</span> Explore Routes
          </a>

          @if (authService.isPassenger()) {
            <a routerLink="/passenger/bookings" routerLinkActive="active" class="nav-item">
              <span class="nav-icon">🎟️</span> My Bookings
            </a>
            <a routerLink="/passenger/payments" routerLinkActive="active" class="nav-item">
              <span class="nav-icon">💳</span> My Payments
            </a>
            <a routerLink="/passenger/cancellations" routerLinkActive="active" class="nav-item">
              <span class="nav-icon">↩️</span> Cancellations
            </a>
            <a routerLink="/passenger/reviews" routerLinkActive="active" class="nav-item">
              <span class="nav-icon">⭐</span> My Reviews
            </a>
          }

          @if (authService.isBusOperator()) {
            <a routerLink="/operator/dashboard" routerLinkActive="active" class="nav-item">
              <span class="nav-icon">📊</span> Dashboard
            </a>
            <a routerLink="/operator/cities" routerLinkActive="active" class="nav-item">
              <span class="nav-icon">🏙️</span> Cities
            </a>
            <a routerLink="/operator/routes" routerLinkActive="active" class="nav-item">
              <span class="nav-icon">🗺️</span> Routes
            </a>
            <a routerLink="/operator/buses" routerLinkActive="active" class="nav-item">
              <span class="nav-icon">🚍</span> Manage Buses
            </a>
            <a routerLink="/operator/schedules" routerLinkActive="active" class="nav-item">
              <span class="nav-icon">📅</span> Schedules
            </a>
            <a routerLink="/operator/payments" routerLinkActive="active" class="nav-item">
              <span class="nav-icon">💰</span> Payments
            </a>
            <a routerLink="/operator/cancellations" routerLinkActive="active" class="nav-item">
              <span class="nav-icon">❌</span> Cancellations
            </a>
          }

          @if (authService.isAdmin()) {
            <a routerLink="/admin/dashboard" routerLinkActive="active" class="nav-item">
              <span class="nav-icon">👑</span> Dashboard
            </a>
            <a routerLink="/admin/users" routerLinkActive="active" class="nav-item">
              <span class="nav-icon">👥</span> Users
            </a>
            <a routerLink="/admin/cities" routerLinkActive="active" class="nav-item">
              <span class="nav-icon">🏙️</span> Cities
            </a>
            <a routerLink="/admin/routes" routerLinkActive="active" class="nav-item">
              <span class="nav-icon">🗺️</span> Routes
            </a>
            <a routerLink="/admin/bus-types" routerLinkActive="active" class="nav-item">
              <span class="nav-icon">🏷️</span> Bus Types
            </a>
            <a routerLink="/admin/bookings" routerLinkActive="active" class="nav-item">
              <span class="nav-icon">📋</span> System Bookings
            </a>
          }
        </div>

        <!-- User Controls -->
        <div class="user-controls">
          @if (authService.isAuthenticated()) {
            <div class="user-profile">
              <div class="avatar">{{ userInitial }}</div>
              <div class="user-info">
                <span class="user-name">{{ authService.currentUser()?.name }}</span>
                <span class="role-badge" [ngClass]="roleName.toLowerCase()">{{ roleName }}</span>
              </div>
            </div>
            <button (click)="logout()" class="btn-logout">
              <span>Logout</span>
            </button>
          } @else {
            <a routerLink="/login" class="btn-login">Login</a>
            <a routerLink="/register" class="btn-register">Register</a>
          }
        </div>
      </div>
    </nav>
  `,
  styles: [`
    .navbar {
      background: rgba(15, 23, 42, 0.85);
      backdrop-filter: blur(16px);
      border-bottom: 1px solid rgba(255, 255, 255, 0.08);
      position: sticky;
      top: 0;
      z-index: 100;
      padding: 0.75rem 1.5rem;
    }
    .nav-container {
      max-width: 1280px;
      margin: 0 auto;
      display: flex;
      align-items: center;
      justify-content: space-between;
      gap: 1.5rem;
    }
    .brand {
      display: flex;
      align-items: center;
      gap: 0.5rem;
      text-decoration: none;
      font-size: 1.35rem;
      font-weight: 800;
      color: #ffffff;
      letter-spacing: -0.02em;
    }
    .brand-icon {
      font-size: 1.6rem;
    }
    .brand-highlight {
      color: #10b981;
    }
    .nav-links {
      display: flex;
      align-items: center;
      gap: 0.5rem;
      flex-wrap: wrap;
    }
    .nav-item {
      display: flex;
      align-items: center;
      gap: 0.4rem;
      padding: 0.5rem 0.85rem;
      border-radius: 8px;
      color: #94a3b8;
      text-decoration: none;
      font-size: 0.88rem;
      font-weight: 500;
      transition: all 0.2s ease;
    }
    .nav-item:hover {
      color: #f8fafc;
      background: rgba(255, 255, 255, 0.05);
    }
    .nav-item.active {
      color: #10b981;
      background: rgba(16, 185, 129, 0.1);
      font-weight: 600;
    }
    .user-controls {
      display: flex;
      align-items: center;
      gap: 1rem;
    }
    .user-profile {
      display: flex;
      align-items: center;
      gap: 0.75rem;
      padding: 0.25rem 0.75rem;
      background: rgba(255, 255, 255, 0.04);
      border-radius: 9999px;
      border: 1px solid rgba(255, 255, 255, 0.06);
    }
    .avatar {
      width: 32px;
      height: 32px;
      border-radius: 50%;
      background: linear-gradient(135deg, #10b981, #3b82f6);
      color: #ffffff;
      display: flex;
      align-items: center;
      justify-content: center;
      font-weight: 700;
      font-size: 0.85rem;
    }
    .user-info {
      display: flex;
      flex-direction: column;
    }
    .user-name {
      color: #f8fafc;
      font-size: 0.82rem;
      font-weight: 600;
    }
    .role-badge {
      font-size: 0.68rem;
      font-weight: 700;
      text-transform: uppercase;
      letter-spacing: 0.05em;
    }
    .role-badge.admin { color: #f59e0b; }
    .role-badge.busoperator { color: #3b82f6; }
    .role-badge.passenger { color: #10b981; }

    .btn-logout {
      background: rgba(239, 68, 68, 0.1);
      color: #ef4444;
      border: 1px solid rgba(239, 68, 68, 0.2);
      padding: 0.45rem 0.9rem;
      border-radius: 8px;
      cursor: pointer;
      font-size: 0.82rem;
      font-weight: 600;
      transition: all 0.2s ease;
    }
    .btn-logout:hover {
      background: #ef4444;
      color: #ffffff;
    }

    .btn-login {
      color: #94a3b8;
      text-decoration: none;
      font-weight: 600;
      font-size: 0.88rem;
      padding: 0.45rem 0.9rem;
    }
    .btn-login:hover { color: #ffffff; }

    .btn-register {
      background: linear-gradient(135deg, #10b981, #059669);
      color: #ffffff;
      text-decoration: none;
      font-weight: 600;
      font-size: 0.88rem;
      padding: 0.45rem 1rem;
      border-radius: 8px;
      box-shadow: 0 4px 12px rgba(16, 185, 129, 0.25);
    }
    .btn-register:hover { opacity: 0.9; }
  `]
})
export class NavbarComponent {
  authService = inject(AuthService);
  private router = inject(Router);

  get userInitial(): string {
    const name = this.authService.currentUser()?.name || '';
    return name ? name.charAt(0).toUpperCase() : 'U';
  }

  get roleName(): string {
    const roleId = this.authService.userRole();
    if (roleId === 1) return 'Admin';
    if (roleId === 2) return 'Passenger';
    if (roleId === 3) return 'BusOperator';
    if (roleId === 4) return 'Driver';
    return 'Guest';
  }

  logout() {
    this.authService.logout();
    this.router.navigate(['/login']);
  }
}
