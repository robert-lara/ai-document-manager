import { HttpErrorResponse } from '@angular/common/http';
import { Component, DestroyRef, computed, inject, signal } from '@angular/core';
import { takeUntilDestroyed, toObservable, toSignal } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router } from '@angular/router';
import { EMPTY, Observable, Subject, catchError, distinctUntilChanged, map, mergeMap, startWith, switchMap, tap, timer } from 'rxjs';
import { describeApiError } from '../../../common/api-error-message.util';
import { PagePosition } from '../../../common/page-position.model';
import { PagerComponent } from '../../../common/pager.component';
import { BreadcrumbsComponent } from '../components/breadcrumbs.component';
import { DocumentListComponent } from '../components/document-list.component';
import { FolderListComponent } from '../components/folder-list.component';
import { LibraryStatsComponent } from '../components/library-stats.component';
import { MoveDialogComponent } from '../components/move-dialog.component';
import { NewFolderFormComponent } from '../components/new-folder-form.component';
import { UploadQueueComponent } from '../components/upload-queue.component';
import { UploadZoneComponent } from '../components/upload-zone.component';
import { DocumentProcessingState } from '../models/document-processing-state.enum';
import { DocumentSummary } from '../models/document-summary.model';
import { FolderContents } from '../models/folder-contents.model';
import { FolderNode } from '../models/folder-node.model';
import { ItemDrop } from '../models/item-drop.model';
import { LibraryItemKind } from '../models/library-item-kind.enum';
import { LibraryItem } from '../models/library-item.model';
import { MoveRequest } from '../models/move-request.model';
import { UploadItem } from '../models/upload-item.model';
import { UploadPlacement } from '../models/upload-placement.enum';
import { UploadRequest } from '../models/upload-request.model';
import { UploadState } from '../models/upload-state.enum';
import { DocumentApiService } from '../services/document-api.service';
import { FolderApiService } from '../services/folder-api.service';

const FOLDER_QUERY_PARAMETER = 'folder';
const HTTP_NOT_FOUND = 404;
const UPLOADS_AT_ONCE = 3;
const PROCESSING_CHECK_MILLISECONDS = 3000;

@Component({
  selector: 'app-library-page',
  imports: [
    BreadcrumbsComponent,
    DocumentListComponent,
    FolderListComponent,
    LibraryStatsComponent,
    MoveDialogComponent,
    NewFolderFormComponent,
    PagerComponent,
    UploadQueueComponent,
    UploadZoneComponent,
  ],
  templateUrl: './library.page.html',
  styleUrl: './library.page.css',
})
export class LibraryPage {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly folderApi = inject(FolderApiService);
  private readonly documentApi = inject(DocumentApiService);
  private readonly destroyRef = inject(DestroyRef);

  private readonly refreshRequests = new Subject<void>();
  private readonly pageRequests = new Subject<PagePosition>();
  private readonly uploadRequests = new Subject<UploadRequest>();
  private nextUploadId = 1;

  private readonly folderId = toSignal(
    this.route.queryParamMap.pipe(map((params) => params.get(FOLDER_QUERY_PARAMETER))),
    { initialValue: null },
  );

  protected readonly contents = signal<FolderContents | null>(null);
  protected readonly isLoading = signal(true);
  protected readonly errorMessage = signal('');
  protected readonly uploads = signal<UploadItem[]>([]);
  protected readonly autoOrganise = signal(false);
  protected readonly moveRequest = signal<MoveRequest | null>(null);
  protected readonly isEmpty = computed(() => {
    const current = this.contents();
    return current !== null && current.folders.length === 0 && current.documents.totalCount === 0;
  });

  constructor() {
    this.watchContents();
    this.processUploads();
  }

  protected openFolder(folderId: string | null): void {
    this.errorMessage.set('');
    void this.router.navigate([], { queryParams: { [FOLDER_QUERY_PARAMETER]: folderId } });
  }

  protected goTo(position: PagePosition): void {
    this.pageRequests.next(position);
  }

  protected createFolder(name: string): void {
    this.runAndRefresh(this.folderApi.create(name, this.folderId()), 'The folder could not be created.');
  }

  protected enqueueUploads(files: File[]): void {
    const folderId = this.folderId();
    const placement = this.autoOrganise() ? UploadPlacement.SuggestedByAssistant : UploadPlacement.InChosenFolder;

    for (const file of files) {
      const uploadId = this.nextUploadId++;
      const item: UploadItem = { id: uploadId, fileName: file.name, state: UploadState.Queued, message: '' };

      this.uploads.update((items) => [...items, item]);
      this.uploadRequests.next({ uploadId, file, folderId, placement });
    }
  }

  protected clearFinishedUploads(): void {
    this.uploads.update((items) =>
      items.filter((item) => item.state === UploadState.Queued || item.state === UploadState.Uploading),
    );
  }

  protected deleteFolder(folder: FolderNode): void {
    const message = `Delete the folder “${folder.name}” and everything inside it? This cannot be undone.`;

    if (confirm(message)) {
      this.runAndRefresh(this.folderApi.delete(folder.id), 'The folder could not be deleted.');
    }
  }

  protected deleteDocument(document: DocumentSummary): void {
    if (confirm(`Delete “${document.name}”? This cannot be undone.`)) {
      this.runAndRefresh(this.documentApi.delete(document.id), 'The document could not be deleted.');
    }
  }

  protected requestMove(item: LibraryItem): void {
    this.folderApi
      .getTree()
      .pipe(takeUntilDestroyed(this.destroyRef))
      .subscribe({
        next: (tree) => this.moveRequest.set({ item, tree }),
        error: (error) => this.errorMessage.set(describeApiError(error, 'The folder list could not be loaded.')),
      });
  }

  protected requestFolderMove(folder: FolderNode): void {
    this.requestMove({ kind: LibraryItemKind.Folder, id: folder.id, name: folder.name });
  }

  protected requestDocumentMove(document: DocumentSummary): void {
    this.requestMove({ kind: LibraryItemKind.Document, id: document.id, name: document.name });
  }

  protected confirmMove(targetFolderId: string | null): void {
    const request = this.moveRequest();

    if (request) {
      this.moveRequest.set(null);
      this.moveItem(request.item, targetFolderId);
    }
  }

  protected handleDrop(drop: ItemDrop): void {
    const isSameFolder = drop.item.kind === LibraryItemKind.Folder && drop.item.id === drop.targetFolderId;
    const isSameLocation = drop.targetFolderId === this.folderId();

    if (!isSameFolder && !isSameLocation) {
      this.moveItem(drop.item, drop.targetFolderId);
    }
  }

  private moveItem(item: LibraryItem, targetFolderId: string | null): void {
    const move =
      item.kind === LibraryItemKind.Folder
        ? this.folderApi.move(item.id, targetFolderId)
        : this.documentApi.move(item.id, targetFolderId);

    this.runAndRefresh(move, `“${item.name}” could not be moved.`);
  }

  private runAndRefresh(action: Observable<unknown>, failureMessage: string): void {
    this.errorMessage.set('');
    action.pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: () => this.refreshRequests.next(),
      error: (error) => this.errorMessage.set(describeApiError(error, failureMessage)),
    });
  }

  private watchContents(): void {
    const folderChanges = this.route.queryParamMap.pipe(
      map((params) => params.get(FOLDER_QUERY_PARAMETER)),
      distinctUntilChanged(),
    );

    folderChanges
      .pipe(
        switchMap((folderId) =>
          this.pageRequests.pipe(
            startWith<PagePosition>({}),
            switchMap((position) => this.refreshRequests.pipe(startWith(undefined), map(() => ({ folderId, position })))),
          ),
        ),
        tap(() => this.isLoading.set(true)),
        switchMap(({ folderId, position }) =>
          this.folderApi.getContents(folderId, position).pipe(
            map((contents) => ({ contents, position })),
            catchError((error) => this.handleLoadFailure(error)),
          ),
        ),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe(({ contents, position }) => {
        if (contents.documents.items.length === 0 && (position.after || position.before)) {
          this.goTo({});
          return;
        }

        this.contents.set(contents);
        this.isLoading.set(false);
      });

    toObservable(this.contents)
      .pipe(
        switchMap((current) =>
          current?.documents.items.some((document) => document.processingState === DocumentProcessingState.Processing)
            ? timer(PROCESSING_CHECK_MILLISECONDS)
            : EMPTY,
        ),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe(() => this.refreshRequests.next());
  }

  private handleLoadFailure(error: unknown): Observable<never> {
    this.isLoading.set(false);

    if (error instanceof HttpErrorResponse && error.status === HTTP_NOT_FOUND) {
      this.openFolder(null);
    } else {
      this.errorMessage.set(describeApiError(error, 'The library could not be loaded.'));
    }

    return EMPTY;
  }

  private processUploads(): void {
    this.uploadRequests
      .pipe(
        mergeMap((request) => this.uploadOne(request), UPLOADS_AT_ONCE),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe();
  }

  private uploadOne(request: UploadRequest): Observable<void> {
    this.updateUpload(request.uploadId, UploadState.Uploading, '');

    return this.documentApi.upload(request.file, request.folderId, request.placement).pipe(
      tap(() => {
        const message = request.placement === UploadPlacement.SuggestedByAssistant ? 'The assistant will file it shortly' : '';
        this.updateUpload(request.uploadId, UploadState.Done, message);
        this.refreshRequests.next();
      }),
      map(() => undefined),
      catchError((error) => {
        this.updateUpload(request.uploadId, UploadState.Failed, describeApiError(error, 'The upload failed.'));
        return [undefined];
      }),
    );
  }

  private updateUpload(uploadId: number, state: UploadState, message: string): void {
    this.uploads.update((items) =>
      items.map((item) => (item.id === uploadId ? { ...item, state, message } : item)),
    );
  }
}
