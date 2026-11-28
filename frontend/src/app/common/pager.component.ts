import { DecimalPipe } from '@angular/common';
import { Component, computed, input, output } from '@angular/core';

@Component({
  selector: 'app-pager',
  imports: [DecimalPipe],
  template: `
    @if (totalCount() > pageSize()) {
      <nav class="pager" aria-label="Pages">
        <span class="pager__range">{{ first() | number }}–{{ last() | number }} of {{ totalCount() | number }}</span>
        <button type="button" class="button button--small" [disabled]="page() <= 1" (click)="pageChange.emit(page() - 1)">
          Previous
        </button>
        <button type="button" class="button button--small" [disabled]="last() >= totalCount()" (click)="pageChange.emit(page() + 1)">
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

    .pager__range {
      margin-right: auto;
      color: var(--text-muted);
      font-size: 0.875rem;
    }
  `,
})
export class PagerComponent {
  readonly page = input.required<number>();
  readonly pageSize = input.required<number>();
  readonly totalCount = input.required<number>();
  readonly pageChange = output<number>();

  protected readonly first = computed(() => (this.page() - 1) * this.pageSize() + 1);
  protected readonly last = computed(() => Math.min(this.page() * this.pageSize(), this.totalCount()));
}
