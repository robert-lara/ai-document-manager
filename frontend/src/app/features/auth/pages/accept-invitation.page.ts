import { Component, computed, inject, signal } from '@angular/core';
import { ActivatedRoute, Router } from '@angular/router';
import { describeApiError } from '../../../common/api-error-message.util';
import { AuthService } from '../../../common/auth.service';

const TOKEN_PARAMETER = 'token';
const MINIMUM_PASSWORD_LENGTH = 12;

@Component({
  selector: 'app-accept-invitation-page',
  templateUrl: './accept-invitation.page.html',
  styleUrl: './accept-invitation.page.css',
})
export class AcceptInvitationPage {
  private readonly auth = inject(AuthService);
  private readonly router = inject(Router);

  protected readonly token = inject(ActivatedRoute).snapshot.queryParamMap.get(TOKEN_PARAMETER) ?? '';
  protected readonly minimumLength = MINIMUM_PASSWORD_LENGTH;
  protected readonly displayName = signal('');
  protected readonly password = signal('');
  protected readonly confirmation = signal('');
  protected readonly errorMessage = signal('');
  protected readonly isBusy = signal(false);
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
      this.password().length >= MINIMUM_PASSWORD_LENGTH &&
      this.password() === this.confirmation() &&
      !this.isBusy(),
  );

  protected updateDisplayName(event: Event): void {
    this.displayName.set((event.target as HTMLInputElement).value);
  }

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
    this.auth.acceptInvitation(this.token, this.displayName().trim(), this.password()).subscribe({
      next: () => void this.router.navigateByUrl('/library'),
      error: (error) => {
        this.errorMessage.set(describeApiError(error, 'The invitation could not be accepted.'));
        this.isBusy.set(false);
      },
    });
  }
}
