import { Component, computed, inject, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { describeApiError } from '../../../common/api-error-message.util';
import { AuthService } from '../../../common/auth.service';

const RETURN_URL_PARAMETER = 'returnUrl';
const DEFAULT_DESTINATION = '/library';

@Component({
  selector: 'app-login-page',
  templateUrl: './login.page.html',
  styleUrl: './login.page.css',
})
export class LoginPage {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);
  private readonly route = inject(ActivatedRoute);

  protected readonly email = signal('');
  protected readonly password = signal('');
  protected readonly errorMessage = signal('');
  protected readonly isBusy = signal(false);
  protected readonly canSubmit = computed(
    () => this.email().trim().length > 0 && this.password().length > 0 && !this.isBusy(),
  );

  constructor() {
    if (this.auth.currentUser()) {
      void this.router.navigateByUrl(DEFAULT_DESTINATION);
    }
  }

  protected updateEmail(event: Event): void {
    this.email.set((event.target as HTMLInputElement).value);
  }

  protected updatePassword(event: Event): void {
    this.password.set((event.target as HTMLInputElement).value);
  }

  protected submit(event: Event): void {
    event.preventDefault();

    if (!this.canSubmit()) {
      return;
    }

    this.isBusy.set(true);
    this.errorMessage.set('');
    this.auth.login(this.email().trim(), this.password()).subscribe({
      next: () => void this.router.navigateByUrl(this.destination()),
      error: (error) => {
        this.errorMessage.set(describeApiError(error, 'Signing in failed. Try again.'));
        this.isBusy.set(false);
      },
    });
  }

  private destination(): string {
    const requested = this.route.snapshot.queryParamMap.get(RETURN_URL_PARAMETER);

    return requested && requested.startsWith('/') && !requested.startsWith('//') ? requested : DEFAULT_DESTINATION;
  }
}
