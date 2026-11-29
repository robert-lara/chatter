import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { environment } from '../../../environment/environment';
import { Flow } from '../models/flow.model';
import { FlowsService } from './flows.service';

describe('FlowsService', () => {
  let service: FlowsService;
  let httpController: HttpTestingController;
  const flowUrl = `${environment.apiUrl}/api/chats/abc/flow`;
  const flow: Flow = {
    revision: 3,
    nodes: [{ id: 'n1', kind: 'Input', promptText: '', x: 1, y: 2, answers: [], evaluator: 'Anthropic' }],
    edges: [],
  };

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(FlowsService);
    httpController = TestBed.inject(HttpTestingController);
  });

  afterEach(() => httpController.verify());

  it('should get the flow of a chat', () => {
    let received: unknown;
    service.getFlow('abc').subscribe((result) => (received = result));

    const request = httpController.expectOne(flowUrl);
    expect(request.request.method).toBe('GET');
    request.flush(flow);

    expect(received).toEqual(flow);
  });

  it('should put the flow of a chat', () => {
    service.saveFlow('abc', flow).subscribe();

    const request = httpController.expectOne(flowUrl);
    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual(flow);
    request.flush({ revision: 4 });
  });
});
