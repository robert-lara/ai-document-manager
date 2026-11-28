import { InlineStyle } from '../models/inline-style.enum';
import { MarkdownBlockKind } from '../models/markdown-block-kind.enum';
import { MarkdownBlock } from '../models/markdown-block.model';
import { MarkdownInline } from '../models/markdown-inline.model';

const INLINE_PATTERN = /(\*\*[^*\n]+\*\*|__[^_\n]+__|`[^`\n]+`|\*[^*\n]+\*)/g;
const HEADING_PATTERN = /^#{1,6}\s+(.*)$/;
const BULLET_PATTERN = /^\s*[-*•]\s+(.*)$/;
const NUMBERED_PATTERN = /^\s*\d+[.)]\s+(.*)$/;
const BOLD_MARKER_LENGTH = 2;
const SINGLE_MARKER_LENGTH = 1;

export function parseMarkdown(source: string): MarkdownBlock[] {
  const blocks: MarkdownBlock[] = [];
  let paragraph: string[] = [];

  const flushParagraph = (): void => {
    if (paragraph.length > 0) {
      blocks.push({ kind: MarkdownBlockKind.Paragraph, items: [parseInline(paragraph.join(' '))] });
      paragraph = [];
    }
  };

  const appendListItem = (kind: MarkdownBlockKind, text: string): void => {
    const last = blocks[blocks.length - 1];

    if (last?.kind === kind) {
      last.items.push(parseInline(text));
    } else {
      blocks.push({ kind, items: [parseInline(text)] });
    }
  };

  for (const line of source.replace(/\r\n/g, '\n').split('\n')) {
    const heading = HEADING_PATTERN.exec(line);
    const bullet = BULLET_PATTERN.exec(line);
    const numbered = NUMBERED_PATTERN.exec(line);

    if (line.trim().length === 0) {
      flushParagraph();
    } else if (heading) {
      flushParagraph();
      blocks.push({ kind: MarkdownBlockKind.Heading, items: [parseInline(heading[1])] });
    } else if (bullet) {
      flushParagraph();
      appendListItem(MarkdownBlockKind.BulletList, bullet[1]);
    } else if (numbered) {
      flushParagraph();
      appendListItem(MarkdownBlockKind.NumberedList, numbered[1]);
    } else {
      paragraph.push(line.trim());
    }
  }

  flushParagraph();

  return blocks;
}

function parseInline(text: string): MarkdownInline[] {
  return text
    .split(INLINE_PATTERN)
    .filter((part) => part.length > 0)
    .map(toInline);
}

function toInline(part: string): MarkdownInline {
  if (part.startsWith('**') || part.startsWith('__')) {
    return { text: part.slice(BOLD_MARKER_LENGTH, -BOLD_MARKER_LENGTH), style: InlineStyle.Bold };
  }

  if (part.startsWith('`')) {
    return { text: part.slice(SINGLE_MARKER_LENGTH, -SINGLE_MARKER_LENGTH), style: InlineStyle.Code };
  }

  if (part.startsWith('*') && part.length > BOLD_MARKER_LENGTH) {
    return { text: part.slice(SINGLE_MARKER_LENGTH, -SINGLE_MARKER_LENGTH), style: InlineStyle.Italic };
  }

  return { text: part, style: InlineStyle.Plain };
}
