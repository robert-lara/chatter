import { HttpClient, provideHttpClient, withInterceptors } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { REQUEST_HEADER_NAME, REQUEST_HEADER_VALUE, requestHeaderInterceptor } from './request-header.interceptor';

describe('requestHeaderInterceptor', () => {
  it('should add the required header to every request', () => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(withInterceptors([requestHeaderInterceptor])), provideHttpClientTesting()],
    });
    const httpController = TestBed.inject(HttpTestingController);

    TestBed.inject(HttpClient).post('/api/chats', {}).subscribe();

    const request = httpController.expectOne('/api/chats');
    expect(request.request.headers.get(REQUEST_HEADER_NAME)).toBe(REQUEST_HEADER_VALUE);
    request.flush(null);
  });
});
