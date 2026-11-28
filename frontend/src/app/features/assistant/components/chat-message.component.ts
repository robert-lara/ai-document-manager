import { Component, computed, input } from '@angular/core';
import { documentContentUrl } from '../../../common/document-content-url.util';
import { ChatMessage } from '../models/chat-message.model';
import { ChatRole } from '../models/chat-role.enum';
import { MarkdownTextComponent } from './markdown-text.component';

@Component({
  selector: 'app-chat-message',
  imports: [MarkdownTextComponent],
  template: `
    <article class="message" [class.message--user]="isUser()">
      @if (isUser()) {
        <p class="message__text">{{ message().content }}</p>
      } @else {
        <app-markdown-text [source]="message().content" />
      }
      @if (message().sources.length > 0) {
        <p class="message__sources">
          Sources:
          @for (source of message().sources; track source.documentId) {
            <a [href]="contentUrl(source.documentId)" [attr.download]="source.name">{{ source.name }}</a>
          }
        </p>
      }
    </article>
  `,
  styles: `
    .message {
      max-width: 85%;
      padding: 0.7rem 1rem;
      border: 1px solid var(--border);
      border-radius: var(--radius);
      background: var(--surface);
    }

    .message--user {
      align-self: flex-end;
      border-color: transparent;
      background: var(--accent);
      color: var(--accent-contrast);
    }

    .message__text {
      margin: 0;
      overflow-wrap: anywhere;
      white-space: pre-wrap;
    }

    .message__sources {
      display: flex;
      flex-wrap: wrap;
      gap: 0.25rem 0.6rem;
      margin: 0.5rem 0 0;
      color: var(--text-muted);
      font-size: 0.85rem;
    }

    .message__sources a {
      color: var(--accent);
    }
  `,
})
export class ChatMessageComponent {
  readonly message = input.required<ChatMessage>();

  protected readonly contentUrl = documentContentUrl;
  protected readonly isUser = computed(() => this.message().role === ChatRole.User);
}
