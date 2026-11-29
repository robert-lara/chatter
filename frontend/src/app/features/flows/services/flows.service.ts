import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environment/environment';
import { Flow } from '../models/flow.model';
import { SaveFlowResponse } from '../models/save-flow-response.model';

@Injectable({ providedIn: 'root' })
export class FlowsService {
  private readonly http = inject(HttpClient);

  getFlow(chatId: string): Observable<Flow> {
    return this.http.get<Flow>(this.flowUrl(chatId));
  }

  saveFlow(chatId: string, flow: Flow): Observable<SaveFlowResponse> {
    return this.http.put<SaveFlowResponse>(this.flowUrl(chatId), flow);
  }

  private flowUrl(chatId: string): string {
    return `${environment.apiUrl}/api/chats/${chatId}/flow`;
  }
}
