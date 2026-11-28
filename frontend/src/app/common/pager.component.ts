import { DecimalPipe } from '@angular/common';
import { Component, input, output } from '@angular/core';
import { PagedList } from './paged-list.model';
import { PagePosition } from './page-position.model';

@Component({
  selector: 'app-pager',
  imports: [DecimalPipe],
  template: `
    @if (list().previousCursor || list().nextCursor) {
      <nav class="pager" aria-label="Pages">
        <span class="pager__total">{{ list().totalCount | number }} documents</span>
        <button
          type="button"
          class="button button--small"
          [disabled]="!list().previousCursor"
          (click)="moved.emit({ before: list().previousCursor! })"
        >
          Previous
        </button>
        <button
          type="button"
          class="button button--small"
          [disabled]="!list().nextCursor"
          (click)="moved.emit({ after: list().nextCursor! })"
        >
          Next
        </button>
      </nav>
    }
  `,
  styles: `
    .pager {
      display: flex;
      align-items: center;
      justify-content: flex-end;
      gap: 0.5rem;
      padding: 0.75rem 1rem;
    }

    .pager__total {
      margin-right: auto;
      color: var(--text-muted);
      font-size: 0.875rem;
    }
  `,
})
export class PagerComponent {
  readonly list = input.required<PagedList<unknown>>();
  readonly moved = output<PagePosition>();
}
