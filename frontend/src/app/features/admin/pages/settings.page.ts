import { Component, inject, signal } from '@angular/core';
import { describeApiError } from '../../../common/api-error-message.util';
import { AdminTabsComponent } from '../components/admin-tabs.component';
import { AdminApiService } from '../services/admin-api.service';

@Component({
  selector: 'app-settings-page',
  imports: [AdminTabsComponent],
  templateUrl: './settings.page.html',
  styleUrl: './settings.page.css',
})
export class SettingsPage {
  private readonly api = inject(AdminApiService);

  protected readonly requireTwoFactor = signal(false);
  protected readonly isBusy = signal(false);
  protected readonly saved = signal(false);
  protected readonly errorMessage = signal('');

  constructor() {
    this.api.getSecuritySettings().subscribe({
      next: (settings) => this.requireTwoFactor.set(settings.requireTwoFactor),
      error: (error) => this.errorMessage.set(describeApiError(error, 'The settings could not be loaded.')),
    });
  }

  protected updateRequireTwoFactor(event: Event): void {
    this.requireTwoFactor.set((event.target as HTMLInputElement).checked);
    this.saved.set(false);
  }

  protected save(event: Event): void {
    event.preventDefault();
    this.isBusy.set(true);
    this.saved.set(false);
    this.errorMessage.set('');
    this.api.saveSecuritySettings({ requireTwoFactor: this.requireTwoFactor() }).subscribe({
      next: () => {
        this.saved.set(true);
        this.isBusy.set(false);
      },
      error: (error) => {
        this.errorMessage.set(describeApiError(error, 'The settings could not be saved.'));
        this.isBusy.set(false);
      },
    });
  }
}
