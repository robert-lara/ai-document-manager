import { Component, computed, input, output, signal } from '@angular/core';
import { FolderNode } from '../models/folder-node.model';
import { LibraryItem } from '../models/library-item.model';
import { LibraryItemKind } from '../models/library-item-kind.enum';
import { collectSubtreeIds } from '../utils/collect-subtree-ids.util';
import { flattenFolderTree } from '../utils/flatten-folder-tree.util';

@Component({
  selector: 'app-move-dialog',
  host: { '(document:keydown.escape)': 'cancelled.emit()' },
  template: `
    <div class="backdrop" (click)="cancelled.emit()" role="presentation">
      <div
        class="dialog card"
        role="dialog"
        aria-modal="true"
        aria-labelledby="move-dialog-title"
        (click)="$event.stopPropagation()"
      >
        <h2 id="move-dialog-title">Move “{{ item().name }}”</h2>
        <p class="dialog__hint">Choose the folder to move it into.</p>

        <ul class="targets" role="listbox" aria-label="Destination folder">
          <li>
            <button
              type="button"
              class="target"
              role="option"
              [attr.aria-selected]="isSelected(null)"
              [class.is-selected]="isSelected(null)"
              [disabled]="isCurrentLocation(null)"
              (click)="choose(null)"
            >
              Library (top level)
            </button>
          </li>
          @for (entry of entries(); track entry.folder.id) {
            <li>
              <button
                type="button"
                class="target"
                role="option"
                [style.padding-left.rem]="0.9 + entry.depth * 1.25"
                [attr.aria-selected]="isSelected(entry.folder.id)"
                [class.is-selected]="isSelected(entry.folder.id)"
                [disabled]="isDisabled(entry.folder.id)"
                (click)="choose(entry.folder.id)"
              >
                {{ entry.folder.name }}
              </button>
            </li>
          }
        </ul>

        <footer class="dialog__footer">
          <button type="button" class="button" (click)="cancelled.emit()">Cancel</button>
          <button type="button" class="button button--primary" [disabled]="!hasChoice()" (click)="confirm()">
            Move here
          </button>
        </footer>
      </div>
    </div>
  `,
  styles: `
    .backdrop {
      position: fixed;
      inset: 0;
      z-index: 20;
      display: grid;
      place-items: center;
      padding: 1rem;
      background: rgb(10 12 20 / 55%);
    }

    .dialog {
      display: flex;
      flex-direction: column;
      gap: 0.75rem;
      width: min(28rem, 100%);
      max-height: min(36rem, 90vh);
      padding: 1.25rem;
    }

    .dialog__hint {
      margin: -0.4rem 0 0;
      color: var(--text-muted);
    }

    .targets {
      display: grid;
      gap: 0.15rem;
      margin: 0;
      padding: 0.25rem;
      overflow-y: auto;
      border: 1px solid var(--border);
      border-radius: 0.6rem;
      list-style: none;
    }

    .target {
      width: 100%;
      padding: 0.45rem 0.9rem;
      border: none;
      border-radius: 0.45rem;
      background: none;
      text-align: left;
    }

    .target:hover:not(:disabled) {
      background: var(--surface-hover);
    }

    .target.is-selected {
      background: var(--accent-soft);
      color: var(--accent);
      font-weight: 600;
    }

    .dialog__footer {
      display: flex;
      justify-content: flex-end;
      gap: 0.5rem;
    }
  `,
})
export class MoveDialogComponent {
  readonly item = input.required<LibraryItem>();
  readonly tree = input.required<FolderNode[]>();
  readonly currentFolderId = input.required<string | null>();

  readonly confirmed = output<string | null>();
  readonly cancelled = output<void>();

  private readonly choice = signal<{ folderId: string | null } | null>(null);

  protected readonly entries = computed(() => flattenFolderTree(this.tree()));
  protected readonly hasChoice = computed(() => this.choice() !== null);

  private readonly blockedIds = computed(() => {
    const movingItem = this.item();
    return movingItem.kind === LibraryItemKind.Folder
      ? collectSubtreeIds(this.tree(), movingItem.id)
      : new Set<string>();
  });

  protected isSelected(folderId: string | null): boolean {
    return this.choice()?.folderId === folderId;
  }

  protected isCurrentLocation(folderId: string | null): boolean {
    return folderId === this.currentFolderId();
  }

  protected isDisabled(folderId: string): boolean {
    return this.isCurrentLocation(folderId) || this.blockedIds().has(folderId);
  }

  protected choose(folderId: string | null): void {
    this.choice.set({ folderId });
  }

  protected confirm(): void {
    const selected = this.choice();

    if (selected) {
      this.confirmed.emit(selected.folderId);
    }
  }
}
