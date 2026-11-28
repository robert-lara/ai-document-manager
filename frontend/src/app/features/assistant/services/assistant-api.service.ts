import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environment/environment';
import { AssistantAnswer } from '../models/assistant-answer.model';
import { ChatMessage } from '../models/chat-message.model';

@Injectable({ providedIn: 'root' })
export class AssistantApiService {
  private readonly http = inject(HttpClient);

  ask(conversation: ChatMessage[]): Observable<AssistantAnswer> {
    const messages = conversation.map((message) => ({ role: message.role, content: message.content }));
    return this.http.post<AssistantAnswer>(`${environment.apiBaseUrl}/assistant/ask`, { messages });
  }
}
