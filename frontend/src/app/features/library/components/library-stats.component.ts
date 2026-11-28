import { Component, computed, input } from '@angular/core';
import { FileSizePipe } from '../../../common/file-size.pipe';

const PERCENT = 100;
const MINIMUM_SEGMENT_PERCENT = 6;

@Component({
  selector: 'app-library-stats',
  imports: [FileSizePipe],
  template: `
    <section class="stats" aria-label="Folder summary">
      <article class="stat card">
        <p class="stat__label">Documents</p>
        <p class="stat__value">{{ documents() }}</p>
        <div class="stat__bar" aria-hidden="true">
          <span class="stat__segment stat__segment--primary" [style.flex-grow]="documentShare()"></span>
          <span class="stat__segment stat__segment--secondary" [style.flex-grow]="folderShare()"></span>
        </div>
        <p class="stat__legend">
          <span class="dot dot--primary"></span>Documents
          <span class="dot dot--secondary"></span>Folders
        </p>
      </article>
      <article class="stat card">
        <p class="stat__label">Folders</p>
        <p class="stat__value">{{ folders() }}</p>
        <p class="stat__hint">in this location</p>
      </article>
      <article class="stat card">
        <p class="stat__label">Size here</p>
        <p class="stat__value stat__value--text">{{ totalBytes() | fileSize }}</p>
        <p class="stat__hint">across the documents shown</p>
      </article>
    </section>
  `,
  styles: `
    .stats {
      display: grid;
      grid-template-columns: repeat(auto-fit, minmax(13rem, 1fr));
      gap: 1rem;
    }

    .stat {
      padding: 1.1rem 1.4rem;
    }

    .stat p {
      margin: 0;
    }

    .stat__label {
      color: var(--text-muted);
      font-size: 0.9rem;
    }

    .stat__value {
      margin-top: 0.15rem;
      font-size: 2.4rem;
      font-weight: 500;
      letter-spacing: -0.03em;
      line-height: 1.15;
    }

    .stat__value--text {
      font-size: 1.9rem;
      line-height: 1.4;
    }

    .stat__hint,
    .stat__legend {
      margin-top: 0.4rem;
      color: var(--text-muted);
      font-size: 0.82rem;
    }

    .stat__bar {
      display: flex;
      gap: 0.3rem;
      height: 0.9rem;
      margin-top: 0.6rem;
    }

    .stat__segment {
      flex-basis: 0;
      min-width: 0.6rem;
      border-radius: 0.4rem;
    }

    .stat__segment--primary,
    .dot--primary {
      background: var(--accent);
    }

    .stat__segment--secondary,
    .dot--secondary {
      background: var(--cta);
    }

    .dot {
      display: inline-block;
      width: 0.5rem;
      height: 0.5rem;
      margin: 0 0.3rem 0 0;
      border-radius: 50%;
    }

    .dot--secondary {
      margin-left: 0.7rem;
    }
  `,
})
export class LibraryStatsComponent {
  readonly documents = input.required<number>();
  readonly folders = input.required<number>();
  readonly totalBytes = input.required<number>();

  private readonly total = computed(() => Math.max(this.documents() + this.folders(), 1));

  protected readonly documentShare = computed(() =>
    Math.max((this.documents() / this.total()) * PERCENT, MINIMUM_SEGMENT_PERCENT),
  );
  protected readonly folderShare = computed(() =>
    Math.max((this.folders() / this.total()) * PERCENT, MINIMUM_SEGMENT_PERCENT),
  );
}
