import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { describeApiError } from '../../../common/api-error-message.util';
import { documentContentUrl } from '../../../common/document-content-url.util';
import { DocumentKindLabelPipe } from '../../../common/document-kind-label.pipe';
import { FileSizePipe } from '../../../common/file-size.pipe';
import { PagedList } from '../../../common/paged-list.model';
import { PagePosition } from '../../../common/page-position.model';
import { PagerComponent } from '../../../common/pager.component';
import { SharedDocument } from '../models/shared-document.model';
import { SharedDocumentApiService } from '../services/shared-document-api.service';

@Component({
  selector: 'app-shared-with-me-page',
  imports: [DatePipe, DocumentKindLabelPipe, FileSizePipe, PagerComponent],
  templateUrl: './shared-with-me.page.html',
  styleUrl: './shared-with-me.page.css',
})
export class SharedWithMePage {
  private readonly api = inject(SharedDocumentApiService);

  protected readonly documents = signal<PagedList<SharedDocument> | null>(null);
  private position: PagePosition = {};
  protected readonly errorMessage = signal('');
  protected readonly isLoading = signal(true);
  protected readonly contentUrl = documentContentUrl;

  constructor() {
    this.reload();
  }

  protected goTo(position: PagePosition): void {
    this.position = position;
    this.reload();
  }

  protected delete(document: SharedDocument): void {
    if (!confirm(`Delete “${document.name}”? This cannot be undone.`)) {
      return;
    }

    this.errorMessage.set('');
    this.api.delete(document.id).subscribe({
      next: () => this.reload(),
      error: (error) => this.errorMessage.set(describeApiError(error, 'The document could not be deleted.')),
    });
  }

  private reload(): void {
    this.api.list(this.position).subscribe({
      next: (documents) => {
        if (documents.items.length === 0 && (this.position.after || this.position.before)) {
          this.goTo({});
          return;
        }

        this.documents.set(documents);
        this.isLoading.set(false);
      },
      error: (error) => {
        this.errorMessage.set(describeApiError(error, 'The shared documents could not be loaded.'));
        this.isLoading.set(false);
      },
    });
  }
}
