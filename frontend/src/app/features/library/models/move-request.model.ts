import { FolderNode } from './folder-node.model';
import { LibraryItem } from './library-item.model';

export interface MoveRequest {
  item: LibraryItem;
  tree: FolderNode[];
}
