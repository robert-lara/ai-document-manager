import { Component, computed, inject, signal } from '@angular/core';
import { RouterLink } from '@angular/router';
import { describeApiError } from '../../../common/api-error-message.util';
import { AuthService } from '../../../common/auth.service';

@Component({
  selector: 'app-forgot-password-page',
  imports: [RouterLink],
  templateUrl: './forgot-password.page.html',
  styleUrl: './forgot-password.page.css',
})
export class ForgotPasswordPage {
  private readonly auth = inject(AuthService);

  protected readonly email = signal('');
  protected readonly errorMessage = signal('');
  protected readonly isBusy = signal(false);
  protected readonly isSent = signal(false);
  protected readonly canSubmit = computed(() => this.email().trim().length > 0 && !this.isBusy());

  protected updateEmail(event: Event): void {
    this.email.set((event.target as HTMLInputElement).value);
  }

  protected submit(event: Event): void {
    event.preventDefault();

    if (!this.canSubmit()) {
      return;
    }

    this.isBusy.set(true);
    this.errorMessage.set('');
    this.auth.forgotPassword(this.email().trim()).subscribe({
      next: () => this.isSent.set(true),
      error: (error) => {
        this.errorMessage.set(describeApiError(error, 'The request failed. Try again.'));
        this.isBusy.set(false);
      },
    });
  }
}
