import { DatePipe } from '@angular/common';
import { Component, input, output } from '@angular/core';
import { DocumentKindLabelPipe } from '../../../common/document-kind-label.pipe';
import { documentContentUrl } from '../../../common/document-content-url.util';
import { FileSizePipe } from '../../../common/file-size.pipe';
import { DocumentProcessingState } from '../models/document-processing-state.enum';
import { DocumentSummary } from '../models/document-summary.model';
import { LibraryItemKind } from '../models/library-item-kind.enum';
import { beginItemDrag } from '../utils/item-drag.util';

@Component({
  selector: 'app-document-list',
  imports: [DatePipe, DocumentKindLabelPipe, FileSizePipe],
  styles: `
    .row__body {
      flex: 1;
      min-width: 0;
    }

    .row__summary {
      display: -webkit-box;
      margin: 0.15rem 0 0;
      overflow: hidden;
      color: var(--text-muted);
      font-size: 0.875rem;
      -webkit-box-orient: vertical;
      -webkit-line-clamp: 2;
      line-clamp: 2;
    }
  `,
  template: `
    <ul class="rows">
      @for (document of documents(); track document.id) {
        <li class="row" draggable="true" (dragstart)="onDragStart($event, document)">
          <div class="row__body">
            <a class="row__main" [href]="contentUrl(document.id)" [attr.download]="document.name">
              <span class="kind-badge">{{ document.kind | documentKindLabel }}</span>
              <span class="row__name">{{ document.name }}</span>
            </a>
            @if (document.processingState === states.Processing) {
              <p class="row__summary">Processing…</p>
            } @else if (document.processingState === states.Unreadable) {
              <p class="row__summary">The text in this file could not be read, so it will not appear in search.</p>
            } @else if (document.summary) {
              <p class="row__summary">{{ document.summary }}</p>
            }
          </div>
          <span class="row__meta">{{ document.sizeInBytes | fileSize }} · {{ document.uploadedAtUtc | date: 'mediumDate' }}</span>
          <div class="row__actions">
            <button type="button" class="button button--small" (click)="moveRequested.emit(document)">Move</button>
            <button type="button" class="button button--small button--danger" (click)="deleteRequested.emit(document)">
              Delete
            </button>
          </div>
        </li>
      }
    </ul>
  `,
})
export class DocumentListComponent {
  readonly documents = input.required<DocumentSummary[]>();
  readonly moveRequested = output<DocumentSummary>();
  readonly deleteRequested = output<DocumentSummary>();

  protected readonly contentUrl = documentContentUrl;
  protected readonly states = DocumentProcessingState;

  protected onDragStart(event: DragEvent, document: DocumentSummary): void {
    beginItemDrag(event, { kind: LibraryItemKind.Document, id: document.id, name: document.name });
  }
}
