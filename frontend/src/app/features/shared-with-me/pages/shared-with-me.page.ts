import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { describeApiError } from '../../../common/api-error-message.util';
import { documentContentUrl } from '../../../common/document-content-url.util';
import { DocumentKindLabelPipe } from '../../../common/document-kind-label.pipe';
import { FileSizePipe } from '../../../common/file-size.pipe';
import { SharedDocument } from '../models/shared-document.model';
import { SharedDocumentApiService } from '../services/shared-document-api.service';

@Component({
  selector: 'app-shared-with-me-page',
  imports: [DatePipe, DocumentKindLabelPipe, FileSizePipe],
  templateUrl: './shared-with-me.page.html',
  styleUrl: './shared-with-me.page.css',
})
export class SharedWithMePage {
  private readonly api = inject(SharedDocumentApiService);

  protected readonly documents = signal<SharedDocument[]>([]);
  protected readonly errorMessage = signal('');
  protected readonly isLoading = signal(true);
  protected readonly contentUrl = documentContentUrl;

  constructor() {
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
    this.api.list().subscribe({
      next: (documents) => {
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
