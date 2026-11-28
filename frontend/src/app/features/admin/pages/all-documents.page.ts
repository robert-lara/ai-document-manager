import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { describeApiError } from '../../../common/api-error-message.util';
import { AuthService } from '../../../common/auth.service';
import { documentContentUrl } from '../../../common/document-content-url.util';
import { DocumentKindLabelPipe } from '../../../common/document-kind-label.pipe';
import { FileSizePipe } from '../../../common/file-size.pipe';
import { AdminTabsComponent } from '../components/admin-tabs.component';
import { PermissionsDialogComponent } from '../components/permissions-dialog.component';
import { AdminDocument } from '../models/admin-document.model';
import { AdminApiService } from '../services/admin-api.service';

@Component({
  selector: 'app-all-documents-page',
  imports: [AdminTabsComponent, DatePipe, DocumentKindLabelPipe, FileSizePipe, PermissionsDialogComponent],
  templateUrl: './all-documents.page.html',
  styleUrl: './all-documents.page.css',
})
export class AllDocumentsPage {
  private readonly api = inject(AdminApiService);
  protected readonly auth = inject(AuthService);

  protected readonly documents = signal<AdminDocument[]>([]);
  protected readonly errorMessage = signal('');
  protected readonly isLoading = signal(true);
  protected readonly editing = signal<AdminDocument | null>(null);
  protected readonly contentUrl = documentContentUrl;

  constructor() {
    this.api.listAllDocuments().subscribe({
      next: (documents) => {
        this.documents.set(documents);
        this.isLoading.set(false);
      },
      error: (error) => {
        this.errorMessage.set(describeApiError(error, 'The documents could not be loaded.'));
        this.isLoading.set(false);
      },
    });
  }
}
