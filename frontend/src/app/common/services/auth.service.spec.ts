import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { environment } from '../../environment/environment';
import { User } from '../models/user.model';
import { AuthService } from './auth.service';

describe('AuthService', () => {
  let service: AuthService;
  let httpController: HttpTestingController;
  const authUrl = `${environment.apiUrl}/api/auth`;
  const admin: User = {
    id: '1',
    email: 'admin@example.com',
    role: 'Admin',
    isActive: true,
    isTwoFactorEnabled: false,
    createdAtUtc: '2026-11-28T00:00:00Z',
  };

  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
    service = TestBed.inject(AuthService);
    httpController = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpController.verify());

  it('should remember the user after logging in', () => {
    service.login({ email: 'admin@example.com', password: 'secret' }).subscribe();

    httpController.expectOne(`${authUrl}/login`).flush({ requiresTwoFactor: false, user: admin });

    expect(service.user()).toEqual(admin);
    expect(service.isAdmin()).toBe(true);
  });

  it('should load no user when the session has expired', async () => {
    const loading = service.load();

    httpController.expectOne(`${authUrl}/me`).flush(null, { status: 401, statusText: 'Unauthorized' });

    expect(await loading).toBeNull();
  });

  it('should load the user only once', async () => {
    const first = service.load();
    httpController.expectOne(`${authUrl}/me`).flush(admin);
    await first;

    const second = await service.load();

    expect(second).toEqual(admin);
    httpController.expectNone(`${authUrl}/me`);
  });

  it('should forget the user after logging out', () => {
    service.login({ email: 'admin@example.com', password: 'secret' }).subscribe();
    httpController.expectOne(`${authUrl}/login`).flush({ requiresTwoFactor: false, user: admin });

    service.logout().subscribe();
    httpController.expectOne(`${authUrl}/logout`).flush(null);

    expect(service.user()).toBeNull();
  });

  it('should ask for a reset link', () => {
    service.forgotPassword({ email: 'admin@example.com' }).subscribe();

    const request = httpController.expectOne(`${authUrl}/forgot-password`);
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({ email: 'admin@example.com' });
    request.flush(null);
  });

  it('should send the reset token with the new password', () => {
    service.resetPassword({ email: 'admin@example.com', token: 't', newPassword: 'a new password' }).subscribe();

    const request = httpController.expectOne(`${authUrl}/reset-password`);
    expect(request.request.body).toEqual({ email: 'admin@example.com', token: 't', newPassword: 'a new password' });
    request.flush(null);
  });

  it('should not start a session while a second step is still needed', () => {
    service.login({ email: 'admin@example.com', password: 'secret' }).subscribe();

    httpController.expectOne(`${authUrl}/login`).flush({ requiresTwoFactor: true, user: null });

    expect(service.user()).toBeNull();
  });

  it('should start the session after the authenticator code is accepted', () => {
    service.completeTwoFactorLogin({ code: '123456' }).subscribe();

    httpController.expectOne(`${authUrl}/login/two-factor`).flush({ requiresTwoFactor: false, user: admin });

    expect(service.user()).toEqual(admin);
  });
});
