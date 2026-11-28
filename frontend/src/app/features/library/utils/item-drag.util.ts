import { LibraryItem } from '../models/library-item.model';

const ITEM_MIME_TYPE = 'application/x-ai-document-manager-item';

export function beginItemDrag(event: DragEvent, item: LibraryItem): void {
  event.dataTransfer?.setData(ITEM_MIME_TYPE, JSON.stringify(item));

  if (event.dataTransfer) {
    event.dataTransfer.effectAllowed = 'move';
  }
}

export function isItemDrag(event: DragEvent): boolean {
  return event.dataTransfer?.types.includes(ITEM_MIME_TYPE) ?? false;
}

export function readDraggedItem(event: DragEvent): LibraryItem | null {
  const serialized = event.dataTransfer?.getData(ITEM_MIME_TYPE);
  return serialized ? (JSON.parse(serialized) as LibraryItem) : null;
}
