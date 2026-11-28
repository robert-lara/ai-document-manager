import { Component, input, output, signal } from '@angular/core';
import { FolderNode } from '../models/folder-node.model';
import { ItemDrop } from '../models/item-drop.model';
import { isItemDrag, readDraggedItem } from '../utils/item-drag.util';

const ROOT_KEY = 'root';

@Component({
  selector: 'app-breadcrumbs',
  template: `
    <nav class="crumbs" aria-label="Folder path">
      <button
        type="button"
        class="crumb"
        [class.is-drop]="hoveredKey() === rootKey"
        (click)="opened.emit(null)"
        (dragover)="onDragOver($event, rootKey)"
        (dragleave)="hoveredKey.set('')"
        (drop)="onDrop($event, null)"
      >
        Library
      </button>
      @for (crumb of crumbs(); track crumb.id) {
        <span class="crumbs__separator" aria-hidden="true">/</span>
        <button
          type="button"
          class="crumb"
          [class.is-drop]="hoveredKey() === crumb.id"
          (click)="opened.emit(crumb.id)"
          (dragover)="onDragOver($event, crumb.id)"
          (dragleave)="hoveredKey.set('')"
          (drop)="onDrop($event, crumb.id)"
        >
          {{ crumb.name }}
        </button>
      }
    </nav>
  `,
  styles: `
    .crumbs {
      display: flex;
      flex-wrap: wrap;
      align-items: center;
      gap: 0.25rem;
    }

    .crumb {
      padding: 0.25rem 0.55rem;
      border: 1px dashed transparent;
      border-radius: 0.45rem;
      background: none;
      color: var(--accent);
      font-weight: 600;
    }

    .crumb:hover {
      background: var(--accent-soft);
    }

    .crumb.is-drop {
      border-color: var(--accent);
      background: var(--accent-soft);
    }

    .crumbs__separator {
      color: var(--text-muted);
    }
  `,
})
export class BreadcrumbsComponent {
  readonly crumbs = input.required<FolderNode[]>();
  readonly opened = output<string | null>();
  readonly itemDropped = output<ItemDrop>();

  protected readonly rootKey = ROOT_KEY;
  protected readonly hoveredKey = signal('');

  protected onDragOver(event: DragEvent, key: string): void {
    if (isItemDrag(event)) {
      event.preventDefault();
      this.hoveredKey.set(key);
    }
  }

  protected onDrop(event: DragEvent, targetFolderId: string | null): void {
    event.preventDefault();
    this.hoveredKey.set('');

    const item = readDraggedItem(event);

    if (item) {
      this.itemDropped.emit({ item, targetFolderId });
    }
  }
}
