import { Component, computed, inject, signal } from '@angular/core';
import { ActivatedRoute } from '@angular/router';
import { AuthService } from '../../../common/auth.service';
import { AccessLevel } from '../models/access-level.enum';
import { ConnectedAppApiService } from '../services/connected-app-api.service';
import { accessLevelOf, describeAccessLevel } from '../utils/access-level.util';

const AUTHORIZE_PATH = '/connect/authorize';
const DECISION_PARAMETER = 'decision';
const DENY = 'deny';
const LOOPBACK_HOSTS = ['localhost', '127.0.0.1'];

@Component({
  selector: 'app-approve-page',
  templateUrl: './approve.page.html',
  styleUrl: './approve.page.css',
})
export class ApprovePage {
  private readonly api = inject(ConnectedAppApiService);
  private readonly query = inject(ActivatedRoute).snapshot.queryParamMap;

  protected readonly auth = inject(AuthService);
  protected readonly authorizePath = AUTHORIZE_PATH;
  protected readonly deny = DENY;
  protected readonly levels = [AccessLevel.ReadOnly, AccessLevel.ReadAndChange];
  protected readonly describe = describeAccessLevel;
  protected readonly fields = this.query.keys
    .filter((key) => key !== DECISION_PARAMETER)
    .map((key) => ({ name: key, value: this.query.get(key) ?? '' }));
  protected readonly requested = accessLevelOf((this.query.get('scope') ?? '').split(' '));
  protected readonly level = signal(this.requested);
  protected readonly appName = signal<string | null>(null);
  protected readonly isUnknownApp = signal(false);
  protected readonly returnAddress = this.parseReturnAddress(this.query.get('redirect_uri'));
  protected readonly isLocalApp = computed(() => LOOPBACK_HOSTS.includes(this.returnAddress?.hostname ?? ''));

  constructor() {
    const clientId = this.query.get('client_id');

    if (!clientId || !this.returnAddress) {
      this.isUnknownApp.set(true);
      return;
    }

    this.api.appName(clientId).subscribe({
      next: (app) => this.appName.set(app.name),
      error: () => this.isUnknownApp.set(true),
    });
  }

  protected choose(level: AccessLevel): void {
    this.level.set(level);
  }

  protected canChoose(level: AccessLevel): boolean {
    return level === AccessLevel.ReadOnly || this.requested === AccessLevel.ReadAndChange;
  }

  private parseReturnAddress(value: string | null): URL | null {
    try {
      return value ? new URL(value) : null;
    } catch {
      return null;
    }
  }
}
