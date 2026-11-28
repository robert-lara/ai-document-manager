import { Component, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { ActivatedRoute, Router, RouterLink } from '@angular/router';
import { Subject, catchError, debounceTime, distinctUntilChanged, map, of, switchMap, tap } from 'rxjs';
import { describeApiError } from '../../../common/api-error-message.util';
import { documentContentUrl } from '../../../common/document-content-url.util';
import { DocumentKindLabelPipe } from '../../../common/document-kind-label.pipe';
import { SearchResultSnippetComponent } from '../components/search-result-snippet.component';
import { SearchResult } from '../models/search-result.model';
import { SearchStatus } from '../models/search-status.enum';
import { SearchApiService } from '../services/search-api.service';

const QUERY_PARAMETER = 'q';
const TYPING_DELAY_MILLISECONDS = 300;

@Component({
  selector: 'app-search-page',
  imports: [DocumentKindLabelPipe, RouterLink, SearchResultSnippetComponent],
  templateUrl: './search.page.html',
  styleUrl: './search.page.css',
})
export class SearchPage {
  private readonly route = inject(ActivatedRoute);
  private readonly router = inject(Router);
  private readonly searchApi = inject(SearchApiService);
  private readonly destroyRef = inject(DestroyRef);
  private readonly typedText = new Subject<string>();

  protected readonly states = SearchStatus;
  protected readonly contentUrl = documentContentUrl;
  protected readonly text = signal(this.route.snapshot.queryParamMap.get(QUERY_PARAMETER) ?? '');
  protected readonly status = signal(SearchStatus.Idle);
  protected readonly results = signal<SearchResult[]>([]);
  protected readonly errorMessage = signal('');

  constructor() {
    this.publishTypedTextToUrl();
    this.searchWhenUrlChanges();
  }

  protected onInput(event: Event): void {
    const value = (event.target as HTMLInputElement).value;

    this.text.set(value);
    this.typedText.next(value);
  }

  private publishTypedTextToUrl(): void {
    this.typedText
      .pipe(debounceTime(TYPING_DELAY_MILLISECONDS), distinctUntilChanged(), takeUntilDestroyed(this.destroyRef))
      .subscribe((value) => {
        const trimmed = value.trim();
        void this.router.navigate([], { queryParams: { [QUERY_PARAMETER]: trimmed || null }, replaceUrl: true });
      });
  }

  private searchWhenUrlChanges(): void {
    this.route.queryParamMap
      .pipe(
        map((params) => params.get(QUERY_PARAMETER)?.trim() ?? ''),
        distinctUntilChanged(),
        tap((query) => this.status.set(query ? SearchStatus.Loading : SearchStatus.Idle)),
        switchMap((query) => (query ? this.runSearch(query) : of([] as SearchResult[]))),
        takeUntilDestroyed(this.destroyRef),
      )
      .subscribe((results) => this.results.set(results));
  }

  private runSearch(query: string) {
    return this.searchApi.search(query).pipe(
      tap(() => this.status.set(SearchStatus.Done)),
      catchError((error) => {
        this.errorMessage.set(describeApiError(error, 'The search failed. Please try again.'));
        this.status.set(SearchStatus.Failed);
        return of([] as SearchResult[]);
      }),
    );
  }
}
