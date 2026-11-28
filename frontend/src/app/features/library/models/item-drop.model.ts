import { LibraryItem } from './library-item.model';

export interface ItemDrop {
  item: LibraryItem;
  targetFolderId: string | null;
}
