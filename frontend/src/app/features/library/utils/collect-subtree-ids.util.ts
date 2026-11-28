import { FolderNode } from '../models/folder-node.model';

export function collectSubtreeIds(nodes: FolderNode[], rootId: string): Set<string> {
  const subtreeIds = new Set<string>([rootId]);
  let foundMore = true;

  while (foundMore) {
    foundMore = false;

    for (const node of nodes) {
      if (node.parentFolderId && subtreeIds.has(node.parentFolderId) && !subtreeIds.has(node.id)) {
        subtreeIds.add(node.id);
        foundMore = true;
      }
    }
  }

  return subtreeIds;
}
