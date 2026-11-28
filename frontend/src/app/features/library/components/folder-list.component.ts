import { Component, input, output, signal } from '@angular/core';
import { FolderNode } from '../models/folder-node.model';
import { ItemDrop } from '../models/item-drop.model';
import { LibraryItemKind } from '../models/library-item-kind.enum';
import { beginItemDrag, isItemDrag, readDraggedItem } from '../utils/item-drag.util';

@Component({
  selector: 'app-folder-list',
  template: `
    <ul class="rows">
      @for (folder of folders(); track folder.id) {
        <li
          class="row"
          draggable="true"
          [class.is-drop]="hoveredId() === folder.id"
          (dragstart)="onDragStart($event, folder)"
          (dragover)="onDragOver($event, folder.id)"
          (dragleave)="hoveredId.set('')"
          (drop)="onDrop($event, folder.id)"
        >
          <button type="button" class="row__main" (click)="opened.emit(folder.id)">
            <svg class="row__icon" viewBox="0 0 24 24" width="22" height="22" aria-hidden="true">
              <path
                fill="currentColor"
                d="M3 6.5A2.5 2.5 0 0 1 5.5 4h3.9c.5 0 .98.2 1.33.55L12 5.8h6.5A2.5 2.5 0 0 1 21 8.3v9.2a2.5 2.5 0 0 1-2.5 2.5h-13A2.5 2.5 0 0 1 3 17.5z"
              />
            </svg>
            <span class="row__name">{{ folder.name }}</span>
          </button>
          <div class="row__actions">
            <button type="button" class="button button--small" (click)="moveRequested.emit(folder)">Move</button>
            <button type="button" class="button button--small button--danger" (click)="deleteRequested.emit(folder)">
              Delete
            </button>
          </div>
        </li>
      }
    </ul>
  `,
})
export class FolderListComponent {
  readonly folders = input.required<FolderNode[]>();
  readonly opened = output<string>();
  readonly moveRequested = output<FolderNode>();
  readonly deleteRequested = output<FolderNode>();
  readonly itemDropped = output<ItemDrop>();

  protected readonly hoveredId = signal('');

  protected onDragStart(event: DragEvent, folder: FolderNode): void {
    beginItemDrag(event, { kind: LibraryItemKind.Folder, id: folder.id, name: folder.name });
  }

  protected onDragOver(event: DragEvent, folderId: string): void {
    if (isItemDrag(event)) {
      event.preventDefault();
      this.hoveredId.set(folderId);
    }
  }

  protected onDrop(event: DragEvent, targetFolderId: string): void {
    event.preventDefault();
    this.hoveredId.set('');

    const item = readDraggedItem(event);

    if (item) {
      this.itemDropped.emit({ item, targetFolderId });
    }
  }
}
