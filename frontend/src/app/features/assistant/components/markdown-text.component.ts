import { NgTemplateOutlet } from '@angular/common';
import { Component, computed, input } from '@angular/core';
import { InlineStyle } from '../models/inline-style.enum';
import { MarkdownBlockKind } from '../models/markdown-block-kind.enum';
import { parseMarkdown } from '../utils/parse-markdown.util';

@Component({
  selector: 'app-markdown-text',
  imports: [NgTemplateOutlet],
  template: `
    @for (block of blocks(); track $index) {
      @switch (block.kind) {
        @case (kinds.Heading) {
          <p class="heading">
            @for (part of block.items[0]; track $index) {
              <ng-container [ngTemplateOutlet]="inline" [ngTemplateOutletContext]="{ $implicit: part }" />
            }
          </p>
        }
        @case (kinds.BulletList) {
          <ul>
            @for (item of block.items; track $index) {
              <li>
                @for (part of item; track $index) {
                  <ng-container [ngTemplateOutlet]="inline" [ngTemplateOutletContext]="{ $implicit: part }" />
                }
              </li>
            }
          </ul>
        }
        @case (kinds.NumberedList) {
          <ol>
            @for (item of block.items; track $index) {
              <li>
                @for (part of item; track $index) {
                  <ng-container [ngTemplateOutlet]="inline" [ngTemplateOutletContext]="{ $implicit: part }" />
                }
              </li>
            }
          </ol>
        }
        @default {
          <p>
            @for (part of block.items[0]; track $index) {
              <ng-container [ngTemplateOutlet]="inline" [ngTemplateOutletContext]="{ $implicit: part }" />
            }
          </p>
        }
      }
    }

    <ng-template #inline let-part>
      @switch (part.style) {
        @case (styles.Bold) {
          <strong>{{ part.text }}</strong>
        }
        @case (styles.Italic) {
          <em>{{ part.text }}</em>
        }
        @case (styles.Code) {
          <code>{{ part.text }}</code>
        }
        @default {
          <span>{{ part.text }}</span>
        }
      }
    </ng-template>
  `,
  styles: `
    :host {
      display: grid;
      gap: 0.5rem;
      overflow-wrap: anywhere;
    }

    p,
    ul,
    ol {
      margin: 0;
    }

    ul,
    ol {
      padding-left: 1.25rem;
    }

    li + li {
      margin-top: 0.2rem;
    }

    .heading {
      font-weight: 600;
    }

    code {
      padding: 0.05rem 0.3rem;
      border-radius: 4px;
      background: var(--accent-soft);
      font-size: 0.9em;
    }
  `,
})
export class MarkdownTextComponent {
  readonly source = input.required<string>();

  protected readonly kinds = MarkdownBlockKind;
  protected readonly styles = InlineStyle;
  protected readonly blocks = computed(() => parseMarkdown(this.source()));
}
