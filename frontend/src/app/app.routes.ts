import { Routes } from '@angular/router';
import { authGuard, roleGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  { path: '', redirectTo: 'schedules', pathMatch: 'full' },
  {
    path: 'login',
    loadComponent: () => import('./features/auth/login.component').then((m) => m.LoginComponent),
  },
  {
    path: 'register',
    loadComponent: () => import('./features/auth/register.component').then((m) => m.RegisterComponent),
  },
  {
    path: 'schedules',
    loadComponent: () => import('./features/passenger/schedules-list.component').then((m) => m.SchedulesListComponent),
  },
  {
    path: 'schedules/:scheduleId/seats',
    loadComponent: () => import('./features/passenger/seat-picker.component').then((m) => m.SeatPickerComponent),
  },
  {
    path: 'schedules/:scheduleId/checkout',
    canActivate: [authGuard],
    loadComponent: () => import('./features/passenger/checkout.component').then((m) => m.CheckoutComponent),
  },

  // Passenger Routes
  {
    path: 'passenger/bookings',
    canActivate: [authGuard],
    loadComponent: () => import('./features/passenger/my-bookings.component').then((m) => m.MyBookingsComponent),
  },
  {
    path: 'passenger/payments',
    canActivate: [authGuard],
    loadComponent: () => import('./features/passenger/my-payments.component').then((m) => m.MyPaymentsComponent),
  },
  {
    path: 'passenger/cancellations',
    canActivate: [authGuard],
    loadComponent: () => import('./features/passenger/my-cancellations.component').then((m) => m.MyCancellationsComponent),
  },
  {
    path: 'passenger/reviews',
    canActivate: [authGuard],
    loadComponent: () => import('./features/passenger/my-reviews.component').then((m) => m.MyReviewsComponent),
  },

  // Bus Operator Routes
  {
    path: 'operator/dashboard',
    canActivate: [authGuard, roleGuard([3])],
    loadComponent: () => import('./features/operator/operator-dashboard.component').then((m) => m.OperatorDashboardComponent),
  },
  {
    path: 'operator/cities',
    canActivate: [authGuard, roleGuard([3])],
    loadComponent: () => import('./features/shared/manage-cities.component').then((m) => m.ManageCitiesComponent),
  },
  {
    path: 'operator/routes',
    canActivate: [authGuard, roleGuard([3])],
    loadComponent: () => import('./features/shared/manage-routes.component').then((m) => m.ManageRoutesComponent),
  },
  {
    path: 'operator/buses',
    canActivate: [authGuard, roleGuard([3])],
    loadComponent: () => import('./features/operator/manage-buses.component').then((m) => m.ManageBusesComponent),
  },
  {
    path: 'operator/schedules',
    canActivate: [authGuard, roleGuard([3])],
    loadComponent: () => import('./features/operator/manage-schedules.component').then((m) => m.ManageSchedulesComponent),
  },
  {
    path: 'operator/payments',
    canActivate: [authGuard, roleGuard([3])],
    loadComponent: () => import('./features/operator/operator-payments.component').then((m) => m.OperatorPaymentsComponent),
  },
  {
    path: 'operator/cancellations',
    canActivate: [authGuard, roleGuard([3])],
    loadComponent: () => import('./features/operator/operator-cancellations.component').then((m) => m.OperatorCancellationsComponent),
  },
  {
    path: 'operator/drivers',
    canActivate: [authGuard, roleGuard([3])],
    loadComponent: () => import('./features/operator/operator-driver.component').then((m) => m.OperatorDriverComponent),
  },
  {
    path: 'operator/reviews',
    canActivate: [authGuard, roleGuard([3])],
    loadComponent: () => import('./features/operator/operator-reviews.component').then((m) => m.OperatorReviewsComponent),
  },

  // Admin Routes
  {
    path: 'admin/dashboard',
    canActivate: [authGuard, roleGuard([1])],
    loadComponent: () => import('./features/admin/admin-dashboard.component').then((m) => m.AdminDashboardComponent),
  },
  {
    path: 'admin/users',
    canActivate: [authGuard, roleGuard([1])],
    loadComponent: () => import('./features/admin/manage-users.component').then((m) => m.ManageUsersComponent),
  },
  {
    path: 'admin/cities',
    canActivate: [authGuard, roleGuard([1])],
    loadComponent: () => import('./features/shared/manage-cities.component').then((m) => m.ManageCitiesComponent),
  },
  {
    path: 'admin/routes',
    canActivate: [authGuard, roleGuard([1])],
    loadComponent: () => import('./features/shared/manage-routes.component').then((m) => m.ManageRoutesComponent),
  },
  {
    path: 'admin/bus-types',
    canActivate: [authGuard, roleGuard([1, 3])],
    loadComponent: () => import('./features/admin/manage-bus-types.component').then((m) => m.ManageBusTypesComponent),
  },
  {
    path: 'admin/bookings',
    canActivate: [authGuard, roleGuard([1])],
    loadComponent: () => import('./features/passenger/my-bookings.component').then((m) => m.MyBookingsComponent),
  },

  { path: '**', redirectTo: 'schedules' },
];
