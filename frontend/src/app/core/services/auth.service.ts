import { Injectable, signal, computed, inject } from '@angular/core';
import { HttpClient } from '@angular/common/http';
import { Store } from '@ngrx/store';
import { Observable, tap } from 'rxjs';
import { User, AuthResponse } from '../models/models';
import * as AuthActions from '../../store/auth/auth.actions';
import { selectCurrentUser, selectAuthToken, selectUserRole } from '../../store/auth/auth.selectors';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private http = inject(HttpClient);
  private store = inject(Store);

  private readonly baseUrl = 'https://localhost:44344/api/Auth';

  // Signals for local quick access
  currentUser = signal<User | null>(null);
  authToken = signal<string | null>(null);

  // Computed signals with numeric type enforcement
  isAuthenticated = computed(() => !!this.authToken() && !!this.currentUser());
  userRole = computed(() => Number(this.currentUser()?.roleId || 0));

  isAdmin = computed(() => this.userRole() === 1);
  isPassenger = computed(() => this.userRole() === 2);
  isBusOperator = computed(() => this.userRole() === 3);
  isDriver = computed(() => this.userRole() === 4);

  constructor() {
    this.loadFromStorage();
  }

  private loadFromStorage() {
    const token = localStorage.getItem('tb_token');
    const userJson = localStorage.getItem('tb_user');
    if (token && userJson) {
      try {
        const user: User = JSON.parse(userJson);
        this.authToken.set(token);
        this.currentUser.set(user);
        this.store.dispatch(AuthActions.setAuthFromStorage({ user, token }));
      } catch {
        this.logout();
      }
    }
  }

  login(credentials: { email: string; password: string }): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(`${this.baseUrl}/login`, credentials).pipe(
      tap((res) => {
        if (res.token && res.user) {
          localStorage.setItem('tb_token', res.token);
          localStorage.setItem('tb_user', JSON.stringify(res.user));
          this.authToken.set(res.token);
          this.currentUser.set(res.user);
          this.store.dispatch(AuthActions.loginSuccess({ authResponse: res }));
        }
      })
    );
  }

  register(userData: any): Observable<any> {
    return this.http.post<any>(`${this.baseUrl}/register`, userData);
  }

  logout() {
    localStorage.removeItem('tb_token');
    localStorage.removeItem('tb_user');
    this.authToken.set(null);
    this.currentUser.set(null);
    this.store.dispatch(AuthActions.logout());
  }

  getToken(): string | null {
    return this.authToken() || localStorage.getItem('tb_token');
  }
}
