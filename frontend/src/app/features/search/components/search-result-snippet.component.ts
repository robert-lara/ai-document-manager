import { Component, computed, input } from '@angular/core';
import { splitSnippet } from '../utils/split-snippet.util';

@Component({
  selector: 'app-search-result-snippet',
  template: `@for (segment of segments(); track $index) {@if (segment.highlighted) {<mark>{{ segment.text }}</mark>} @else {<span>{{ segment.text }}</span>}}`,
  styles: `
    mark {
      padding: 0 0.1em;
      border-radius: 0.2em;
      background: var(--mark);
      color: inherit;
    }
  `,
})
export class SearchResultSnippetComponent {
  readonly snippet = input.required<string>();

  protected readonly segments = computed(() => splitSnippet(this.snippet()));
}
