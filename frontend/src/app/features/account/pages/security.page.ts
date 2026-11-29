import { Component, computed, inject, signal } from '@angular/core';
import { Router } from '@angular/router';
import QRCode from 'qrcode';
import { describeApiError } from '../../../common/api-error-message.util';
import { AuthService } from '../../../common/auth.service';
import { ConnectedAppsComponent } from '../../connect/components/connected-apps.component';
import { TwoFactorSetup } from '../models/two-factor-setup.model';
import { TwoFactorStatus } from '../models/two-factor-status.model';
import { TwoFactorApiService } from '../services/two-factor-api.service';

const CODE_LENGTH = 6;

@Component({
  selector: 'app-security-page',
  imports: [ConnectedAppsComponent],
  templateUrl: './security.page.html',
  styleUrl: './security.page.css',
})
export class SecurityPage {
  private readonly api = inject(TwoFactorApiService);
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly setupWasRequired = this.auth.currentUser()?.mustSetUpTwoFactor === true;

  protected readonly status = signal<TwoFactorStatus | null>(null);
  protected readonly setup = signal<TwoFactorSetup | null>(null);
  protected readonly qrCode = signal('');
  protected readonly code = signal('');
  protected readonly recoveryCodes = signal<string[] | null>(null);
  protected readonly copied = signal(false);
  protected readonly errorMessage = signal('');
  protected readonly isBusy = signal(false);
  protected readonly canEnable = computed(() => this.code().trim().length === CODE_LENGTH && !this.isBusy());

  constructor() {
    this.reload();
  }

  protected updateCode(event: Event): void {
    this.code.set((event.target as HTMLInputElement).value);
  }

  protected startSetup(): void {
    this.begin();
    this.api.setup().subscribe({
      next: (setup) => {
        this.code.set('');
        QRCode.toDataURL(setup.authenticatorUri).then(
          (url) => {
            this.qrCode.set(url);
            this.setup.set(setup);
            this.isBusy.set(false);
          },
          () => this.fail('The QR code could not be created.'),
        );
      },
      error: (error) => this.fail(describeApiError(error, 'Two-factor sign-in could not be started.')),
    });
  }

  protected enable(event: Event): void {
    event.preventDefault();

    if (!this.canEnable()) {
      return;
    }

    this.begin();
    this.api.enable(this.code().trim()).subscribe({
      next: (result) => {
        this.setup.set(null);
        this.recoveryCodes.set(result.recoveryCodes);
        this.auth.restore().subscribe();
        this.reload();
      },
      error: (error) => this.fail(describeApiError(error, 'That code did not work. Try again.')),
    });
  }

  protected newCodes(): void {
    this.begin();
    this.api.newRecoveryCodes().subscribe({
      next: (result) => {
        this.recoveryCodes.set(result.recoveryCodes);
        this.reload();
      },
      error: (error) => this.fail(describeApiError(error, 'New recovery codes could not be created.')),
    });
  }

  protected turnOff(): void {
    if (!window.confirm('Turn off two-factor sign-in?')) {
      return;
    }

    this.begin();
    this.api.disable().subscribe({
      next: () => this.reload(),
      error: (error) => this.fail(describeApiError(error, 'Two-factor sign-in could not be turned off.')),
    });
  }

  protected savedCodes(): void {
    this.recoveryCodes.set(null);

    if (this.setupWasRequired) {
      void this.router.navigate(['/library']);
    }
  }

  protected copyCodes(codes: string[]): void {
    void navigator.clipboard.writeText(codes.join('\n')).then(() => this.copied.set(true));
  }

  private begin(): void {
    this.isBusy.set(true);
    this.errorMessage.set('');
    this.copied.set(false);
  }

  private fail(message: string): void {
    this.errorMessage.set(message);
    this.isBusy.set(false);
  }

  private reload(): void {
    this.api.status().subscribe({
      next: (status) => {
        this.status.set(status);
        this.isBusy.set(false);
      },
      error: (error) => this.fail(describeApiError(error, 'Your security settings could not be loaded.')),
    });
  }
}
