import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { describeApiError } from '../../../common/api-error-message.util';
import { ConnectedApp } from '../models/connected-app.model';
import { ConnectedAppApiService } from '../services/connected-app-api.service';
import { accessLevelOf, describeAccessLevel } from '../utils/access-level.util';

@Component({
  selector: 'app-connected-apps',
  imports: [DatePipe],
  template: `
    <div class="card panel">
      <h2>Connected apps</h2>
      @if (errorMessage()) {
        <p class="banner" role="alert">{{ errorMessage() }}</p>
      }
      @if (apps(); as list) {
        @if (list.length === 0) {
          <p class="muted">No apps are connected. Connect Claude from Claude itself to see it here.</p>
        } @else {
          <ul class="apps">
            @for (app of list; track app.id) {
              <li class="apps__item">
                <div>
                  <strong>{{ app.appName }}</strong>
                  <p class="muted">
                    {{ describe(app.scopes) }}
                    @if (app.connectedAtUtc) {
                      · connected {{ app.connectedAtUtc | date: 'mediumDate' }}
                    }
                  </p>
                </div>
                <button type="button" class="button button--danger" [disabled]="isBusy()" (click)="disconnect(app)">
                  Disconnect
                </button>
              </li>
            }
          </ul>
        }
      }
    </div>
  `,
  styles: `
    .panel {
      display: grid;
      gap: 0.75rem;
      padding: 1.1rem 1.4rem;
    }

    .panel h2 {
      font-size: 1.05rem;
    }

    .panel p {
      margin: 0;
    }

    .muted {
      color: var(--text-muted);
    }

    .apps {
      display: grid;
      gap: 0.75rem;
      margin: 0;
      padding: 0;
      list-style: none;
    }

    .apps__item {
      display: flex;
      justify-content: space-between;
      align-items: center;
      gap: 1rem;
    }
  `,
})
export class ConnectedAppsComponent {
  private readonly api = inject(ConnectedAppApiService);

  protected readonly apps = signal<ConnectedApp[] | null>(null);
  protected readonly errorMessage = signal('');
  protected readonly isBusy = signal(false);

  constructor() {
    this.reload();
  }

  protected describe(scopes: readonly string[]): string {
    return describeAccessLevel(accessLevelOf(scopes));
  }

  protected disconnect(app: ConnectedApp): void {
    this.isBusy.set(true);
    this.errorMessage.set('');
    this.api.disconnect(app.id).subscribe({
      next: () => this.reload(),
      error: (error) => {
        this.errorMessage.set(describeApiError(error, `${app.appName} could not be disconnected.`));
        this.isBusy.set(false);
      },
    });
  }

  private reload(): void {
    this.api.list().subscribe({
      next: (apps) => {
        this.apps.set(apps);
        this.isBusy.set(false);
      },
      error: (error) => {
        this.errorMessage.set(describeApiError(error, 'Connected apps could not be loaded.'));
        this.isBusy.set(false);
      },
    });
  }
}
