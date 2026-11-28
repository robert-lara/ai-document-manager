import { Component, computed, inject, signal } from '@angular/core';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { describeApiError } from '../../../common/api-error-message.util';
import { AuthService } from '../../../common/auth.service';

const EMAIL_PARAMETER = 'email';
const TOKEN_PARAMETER = 'token';
const MINIMUM_PASSWORD_LENGTH = 12;

@Component({
  selector: 'app-reset-password-page',
  imports: [RouterLink],
  templateUrl: './reset-password.page.html',
  styleUrl: './reset-password.page.css',
})
export class ResetPasswordPage {
  private readonly auth = inject(AuthService);
  private readonly query = inject(ActivatedRoute).snapshot.queryParamMap;

  protected readonly email = this.query.get(EMAIL_PARAMETER) ?? '';
  protected readonly token = this.query.get(TOKEN_PARAMETER) ?? '';
  protected readonly minimumLength = MINIMUM_PASSWORD_LENGTH;
  protected readonly password = signal('');
  protected readonly confirmation = signal('');
  protected readonly errorMessage = signal('');
  protected readonly isBusy = signal(false);
  protected readonly isDone = signal(false);
  protected readonly passwordProblem = computed(() => {
    if (this.password().length > 0 && this.password().length < MINIMUM_PASSWORD_LENGTH) {
      return `Use at least ${MINIMUM_PASSWORD_LENGTH} characters.`;
    }

    if (this.confirmation().length > 0 && this.confirmation() !== this.password()) {
      return 'The passwords do not match.';
    }

    return '';
  });
  protected readonly canSubmit = computed(
    () =>
      this.token.length > 0 &&
      this.email.length > 0 &&
      this.password().length >= MINIMUM_PASSWORD_LENGTH &&
      this.password() === this.confirmation() &&
      !this.isBusy(),
  );

  protected updatePassword(event: Event): void {
    this.password.set((event.target as HTMLInputElement).value);
  }

  protected updateConfirmation(event: Event): void {
    this.confirmation.set((event.target as HTMLInputElement).value);
  }

  protected submit(event: Event): void {
    event.preventDefault();

    if (!this.canSubmit()) {
      return;
    }

    this.isBusy.set(true);
    this.errorMessage.set('');
    this.auth.resetPassword(this.email, this.token, this.password()).subscribe({
      next: () => this.isDone.set(true),
      error: (error) => {
        this.errorMessage.set(describeApiError(error, 'The password could not be reset.'));
        this.isBusy.set(false);
      },
    });
  }
}
