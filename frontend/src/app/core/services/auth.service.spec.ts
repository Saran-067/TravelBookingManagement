import { describe, it, expect, beforeEach, afterEach } from 'vitest';
import { TestBed } from '@angular/core/testing';
import { HttpClientTestingModule, HttpTestingController } from '@angular/common/http/testing';
import { provideMockStore } from '@ngrx/store/testing';
import { AuthService } from './auth.service';
import { User, AuthResponse } from '../models/models';

describe('AuthService', () => {
  let service: AuthService;
  let httpMock: HttpTestingController;

  const mockUser: User = {
    userId: 1,
    name: 'Admin User',
    email: 'admin@bus.com',
    roleId: 1,
    isActive: true,
  };

  const mockAuthResponse: AuthResponse = {
    token: 'jwt_mock_token_123',
    expiration: '2026-12-31T23:59:59Z',
    user: mockUser,
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [HttpClientTestingModule],
      providers: [AuthService, provideMockStore({})],
    });

    service = TestBed.inject(AuthService);
    httpMock = TestBed.inject(HttpTestingController);
    localStorage.clear();
  });

  afterEach(() => {
    httpMock.verify();
    localStorage.clear();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should compute userRole and isAdmin correctly for Admin roleId (1)', () => {
    service.currentUser.set(mockUser);
    service.authToken.set('jwt_mock_token_123');

    expect(service.userRole()).toBe(1);
    expect(service.isAdmin()).toBe(true);
    expect(service.isBusOperator()).toBe(false);
    expect(service.isPassenger()).toBe(false);
    expect(service.isAuthenticated()).toBe(true);
  });

  it('should handle login API request successfully', () => {
    const credentials = { email: 'admin@bus.com', password: 'Admin@123' };

    service.login(credentials).subscribe((res) => {
      expect(res.token).toBe('jwt_mock_token_123');
      expect(res.user.name).toBe('Admin User');
    });

    const req = httpMock.expectOne('https://localhost:44344/api/Auth/login');
    expect(req.request.method).toBe('POST');
    req.flush(mockAuthResponse);

    expect(localStorage.getItem('tb_token')).toBe('jwt_mock_token_123');
  });

  it('should clear local signals and localStorage on logout', () => {
    localStorage.setItem('tb_token', 'jwt_mock_token_123');
    service.authToken.set('jwt_mock_token_123');
    service.currentUser.set(mockUser);

    service.logout();

    expect(service.authToken()).toBeNull();
    expect(service.currentUser()).toBeNull();
    expect(localStorage.getItem('tb_token')).toBeNull();
    expect(service.isAuthenticated()).toBe(false);
  });
});
