import { SnippetSegment } from '../models/snippet-segment.model';

const HIGHLIGHT_START = '⟦';
const HIGHLIGHT_END = '⟧';

export function splitSnippet(snippet: string): SnippetSegment[] {
  const segments: SnippetSegment[] = [];
  let remaining = snippet;

  while (remaining.length > 0) {
    const start = remaining.indexOf(HIGHLIGHT_START);
    const end = start === -1 ? -1 : remaining.indexOf(HIGHLIGHT_END, start + 1);

    if (start === -1 || end === -1) {
      segments.push({ text: remaining, highlighted: false });
      break;
    }

    if (start > 0) {
      segments.push({ text: remaining.slice(0, start), highlighted: false });
    }

    segments.push({ text: remaining.slice(start + 1, end), highlighted: true });
    remaining = remaining.slice(end + 1);
  }

  return segments;
}
