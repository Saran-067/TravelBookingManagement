import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { ToastService } from '../services/toast.service';
import { AuthService } from '../services/auth.service';
import { Router } from '@angular/router';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const toastService = inject(ToastService);
  const authService = inject(AuthService);
  const router = inject(Router);

  return next(req).pipe(
    catchError((error) => {
      let errorMessage = 'An unexpected error occurred.';

      if (error.error && error.error.message) {
        errorMessage = error.error.message;
      } else if (error.error && error.error.detail) {
        errorMessage = error.error.detail;
      } else if (typeof error.error === 'string') {
        errorMessage = error.error;
      } else if (error.statusText) {
        errorMessage = `Error ${error.status}: ${error.statusText}`;
      }

      if (error.status === 401) {
        toastService.error('Session expired. Please log in again.');
        authService.logout();
        router.navigate(['/login']);
      } else if (error.status === 403) {
        toastService.error('Access denied: You do not have permission.');
      } else {
        toastService.error(errorMessage);
      }

      return throwError(() => error);
    })
  );
};
