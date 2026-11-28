import { MarkdownBlockKind } from './markdown-block-kind.enum';
import { MarkdownInline } from './markdown-inline.model';

export interface MarkdownBlock {
  kind: MarkdownBlockKind;
  items: MarkdownInline[][];
}
