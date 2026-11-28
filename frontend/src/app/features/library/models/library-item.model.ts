import { LibraryItemKind } from './library-item-kind.enum';

export interface LibraryItem {
  kind: LibraryItemKind;
  id: string;
  name: string;
}
