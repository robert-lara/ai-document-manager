import { Component, ElementRef, effect, inject, signal, viewChild } from '@angular/core';
import { describeApiError } from '../../../common/api-error-message.util';
import { ChatMessageComponent } from '../components/chat-message.component';
import { ChatMessage } from '../models/chat-message.model';
import { ChatRole } from '../models/chat-role.enum';
import { AssistantApiService } from '../services/assistant-api.service';

const MAXIMUM_MESSAGES_SENT = 20;

@Component({
  selector: 'app-assistant-page',
  imports: [ChatMessageComponent],
  templateUrl: './assistant.page.html',
  styleUrl: './assistant.page.css',
})
export class AssistantPage {
  private readonly assistantApi = inject(AssistantApiService);
  private readonly bottom = viewChild<ElementRef<HTMLElement>>('bottom');

  protected readonly messages = signal<ChatMessage[]>([]);
  protected readonly draft = signal('');
  protected readonly isThinking = signal(false);
  protected readonly errorMessage = signal('');

  constructor() {
    effect(() => {
      this.messages();
      this.isThinking();
      setTimeout(() => this.bottom()?.nativeElement.scrollIntoView({ block: 'end' }));
    });
  }

  protected updateDraft(event: Event): void {
    this.draft.set((event.target as HTMLTextAreaElement).value);
  }

  protected sendOnEnter(event: Event): void {
    const keyboardEvent = event as KeyboardEvent;

    if (!keyboardEvent.shiftKey) {
      keyboardEvent.preventDefault();
      this.send();
    }
  }

  protected startOver(): void {
    this.messages.set([]);
    this.errorMessage.set('');
  }

  protected send(): void {
    const question = this.draft().trim();

    if (question.length === 0 || this.isThinking()) {
      return;
    }

    this.messages.update((current) => [...current, { role: ChatRole.User, content: question, sources: [] }]);
    this.draft.set('');
    this.errorMessage.set('');
    this.isThinking.set(true);

    this.assistantApi.ask(this.messages().slice(-MAXIMUM_MESSAGES_SENT)).subscribe({
      next: (answer) => {
        this.messages.update((current) => [
          ...current,
          { role: ChatRole.Assistant, content: answer.answer, sources: answer.sources },
        ]);
        this.isThinking.set(false);
      },
      error: (error) => {
        this.errorMessage.set(describeApiError(error, 'The assistant could not answer. Please try again.'));
        this.isThinking.set(false);
      },
    });
  }
}
