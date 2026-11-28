import { Component, computed, input, output } from '@angular/core';
import { UploadItem } from '../models/upload-item.model';
import { UploadState } from '../models/upload-state.enum';

@Component({
  selector: 'app-upload-queue',
  template: `
    @if (items().length > 0) {
      <section class="queue card" aria-label="Uploads">
        <header class="queue__header">
          <h2>Uploads</h2>
          @if (hasFinishedItems()) {
            <button type="button" class="button button--small" (click)="clearFinished.emit()">Clear finished</button>
          }
        </header>
        <ul class="queue__list">
          @for (item of items(); track item.id) {
            <li class="queue__item" [class.is-failed]="item.state === states.Failed">
              <span class="queue__name">{{ item.fileName }}</span>
              <span class="queue__status">
                @switch (item.state) {
                  @case (states.Queued) {
                    Waiting
                  }
                  @case (states.Uploading) {
                    Uploading and indexing…
                  }
                  @case (states.Done) {
                    {{ item.message || 'Added' }}
                  }
                  @case (states.Failed) {
                    {{ item.message }}
                  }
                }
              </span>
            </li>
          }
        </ul>
      </section>
    }
  `,
  styles: `
    .queue {
      padding: 0.75rem 1rem;
    }

    .queue__header {
      display: flex;
      align-items: center;
      justify-content: space-between;
      margin-bottom: 0.5rem;
    }

    .queue__header h2 {
      font-size: 0.95rem;
    }

    .queue__list {
      display: grid;
      gap: 0.35rem;
      margin: 0;
      padding: 0;
      list-style: none;
    }

    .queue__item {
      display: flex;
      justify-content: space-between;
      gap: 1rem;
      font-size: 0.9rem;
    }

    .queue__name {
      overflow: hidden;
      text-overflow: ellipsis;
      white-space: nowrap;
    }

    .queue__status {
      color: var(--text-muted);
      text-align: right;
    }

    .queue__item.is-failed .queue__status {
      color: var(--danger);
    }
  `,
})
export class UploadQueueComponent {
  readonly items = input.required<UploadItem[]>();
  readonly clearFinished = output<void>();

  protected readonly states = UploadState;
  protected readonly hasFinishedItems = computed(() =>
    this.items().some((item) => item.state === UploadState.Done || item.state === UploadState.Failed),
  );
}
