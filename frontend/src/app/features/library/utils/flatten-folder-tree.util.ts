import { FolderNode } from '../models/folder-node.model';
import { FolderTreeEntry } from '../models/folder-tree-entry.model';

export function flattenFolderTree(nodes: FolderNode[]): FolderTreeEntry[] {
  const entries: FolderTreeEntry[] = [];
  const childrenByParent = new Map<string | null, FolderNode[]>();

  for (const node of nodes) {
    const siblings = childrenByParent.get(node.parentFolderId) ?? [];
    siblings.push(node);
    childrenByParent.set(node.parentFolderId, siblings);
  }

  const visit = (parentId: string | null, depth: number): void => {
    for (const folder of childrenByParent.get(parentId) ?? []) {
      entries.push({ folder, depth });
      visit(folder.id, depth + 1);
    }
  };

  visit(null, 0);
  return entries;
}
