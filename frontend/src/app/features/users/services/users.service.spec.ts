import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { environment } from '../../../environment/environment';
import { UsersService } from './users.service';

describe('UsersService', () => {
  let service: UsersService;
  let httpController: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
    service = TestBed.inject(UsersService);
    httpController = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpController.verify());

  it('should create an invitation', () => {
    service.invite({ email: 'new@example.com', role: 'Member' }).subscribe();

    const request = httpController.expectOne(`${environment.apiUrl}/api/invitations`);
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({ email: 'new@example.com', role: 'Member' });
    request.flush({ token: 't', expiresAtUtc: '2026-12-05T00:00:00Z' });
  });

  it('should deactivate a user', () => {
    service.setActive('42', false).subscribe();

    const request = httpController.expectOne(`${environment.apiUrl}/api/users/42/active`);
    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual({ isActive: false });
    request.flush(null);
  });
});
