import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { environment } from '../../../environment/environment';
import { TwoFactorService } from './two-factor.service';

describe('TwoFactorService', () => {
  let service: TwoFactorService;
  let httpController: HttpTestingController;
  const url = `${environment.apiUrl}/api/auth/two-factor`;

  beforeEach(() => {
    TestBed.configureTestingModule({ providers: [provideHttpClient(), provideHttpClientTesting()] });
    service = TestBed.inject(TwoFactorService);
    httpController = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpController.verify());

  it('should send the code when turning two-factor on', () => {
    service.enable('123456').subscribe();

    const request = httpController.expectOne(`${url}/enable`);
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({ code: '123456' });
    request.flush({ codes: [] });
  });

  it('should send the password when turning two-factor off', () => {
    service.disable('secret').subscribe();

    const request = httpController.expectOne(`${url}/disable`);
    expect(request.request.body).toEqual({ password: 'secret' });
    request.flush(null);
  });
});
