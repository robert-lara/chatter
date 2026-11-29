import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { environment } from '../../../environment/environment';
import { ChatsService } from './chats.service';

describe('ChatsService', () => {
  let service: ChatsService;
  let httpController: HttpTestingController;
  const chatsUrl = `${environment.apiUrl}/api/chats`;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(ChatsService);
    httpController = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpController.verify());

  it('should list the chats', () => {
    let received: unknown;
    service.listChats().subscribe((chats) => (received = chats));

    const request = httpController.expectOne(chatsUrl);
    expect(request.request.method).toBe('GET');
    request.flush([{ id: '1', title: 'Planning', createdAtUtc: '2026-11-16T12:00:00' }]);

    expect(received).toEqual([{ id: '1', title: 'Planning', createdAtUtc: '2026-11-16T12:00:00' }]);
  });

  it('should get one chat by id', () => {
    service.getChat('abc').subscribe();

    const request = httpController.expectOne(`${chatsUrl}/abc`);
    expect(request.request.method).toBe('GET');
    request.flush({ id: 'abc', title: 'Planning', createdAtUtc: '2026-11-16T12:00:00', useHistory: true, messages: [] });
  });

  it('should post a message to a chat', () => {
    let received: unknown;
    service.sendMessage('abc', { content: 'hello' }).subscribe((response) => (received = response));

    const request = httpController.expectOne(`${chatsUrl}/abc/messages`);
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({ content: 'hello' });
    const reply = {
      userMessage: { id: '1', role: 'User', content: 'hello', createdAtUtc: '2026-11-16T12:00:00' },
      replyMessage: { id: '2', role: 'Assistant', content: 'hi', createdAtUtc: '2026-11-16T12:00:01' },
    };
    request.flush(reply);

    expect(received).toEqual(reply);
  });

  it('should post a new chat', () => {
    service.createChat({ title: 'Planning' }).subscribe();

    const request = httpController.expectOne(chatsUrl);
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual({ title: 'Planning' });
    request.flush({ id: 'abc' });
  });

  it('should turn chat memory off', () => {
    service.setHistory('abc', false).subscribe();

    const request = httpController.expectOne(`${environment.apiUrl}/api/chats/abc/history`);
    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual({ useHistory: false });
    request.flush(null);
  });

  it('should rename a chat', () => {
    service.renameChat('abc', 'New name').subscribe();

    const request = httpController.expectOne(`${environment.apiUrl}/api/chats/abc`);
    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual({ title: 'New name' });
    request.flush(null);
  });

  it('should delete a chat', () => {
    service.deleteChat('abc').subscribe();

    const request = httpController.expectOne(`${environment.apiUrl}/api/chats/abc`);
    expect(request.request.method).toBe('DELETE');
    request.flush(null);
  });
});
