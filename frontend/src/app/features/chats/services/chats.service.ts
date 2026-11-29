import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environment/environment';
import { ChatDetail } from '../models/chat-detail.model';
import { ChatSummary } from '../models/chat-summary.model';
import { CreateChatRequest } from '../models/create-chat-request.model';
import { CreateChatResponse } from '../models/create-chat-response.model';
import { SendMessageRequest } from '../models/send-message-request.model';
import { SendMessageResponse } from '../models/send-message-response.model';

@Injectable({ providedIn: 'root' })
export class ChatsService {
  private readonly http = inject(HttpClient);
  private readonly chatsUrl = `${environment.apiUrl}/api/chats`;

  listChats(): Observable<ChatSummary[]> {
    return this.http.get<ChatSummary[]>(this.chatsUrl);
  }

  getChat(chatId: string): Observable<ChatDetail> {
    return this.http.get<ChatDetail>(`${this.chatsUrl}/${chatId}`);
  }

  createChat(request: CreateChatRequest): Observable<CreateChatResponse> {
    return this.http.post<CreateChatResponse>(this.chatsUrl, request);
  }

  sendMessage(chatId: string, request: SendMessageRequest): Observable<SendMessageResponse> {
    return this.http.post<SendMessageResponse>(`${this.chatsUrl}/${chatId}/messages`, request);
  }

  setHistory(chatId: string, useHistory: boolean): Observable<void> {
    return this.http.put<void>(`${this.chatsUrl}/${chatId}/history`, { useHistory });
  }

  renameChat(chatId: string, title: string): Observable<void> {
    return this.http.put<void>(`${this.chatsUrl}/${chatId}`, { title });
  }

  deleteChat(chatId: string): Observable<void> {
    return this.http.delete<void>(`${this.chatsUrl}/${chatId}`);
  }
}
