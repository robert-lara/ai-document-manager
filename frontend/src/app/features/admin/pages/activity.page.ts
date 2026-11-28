import { DatePipe } from '@angular/common';
import { Component, inject, signal } from '@angular/core';
import { describeApiError } from '../../../common/api-error-message.util';
import { AdminTabsComponent } from '../components/admin-tabs.component';
import { AUDIT_ACTION_LABELS } from '../models/audit-action-labels.constant';
import { AuditEntry } from '../models/audit-entry.model';
import { AdminApiService } from '../services/admin-api.service';

const PAGE_SIZE = 50;

@Component({
  selector: 'app-activity-page',
  imports: [AdminTabsComponent, DatePipe],
  templateUrl: './activity.page.html',
  styleUrl: './activity.page.css',
})
export class ActivityPage {
  private readonly api = inject(AdminApiService);

  protected readonly entries = signal<AuditEntry[]>([]);
  protected readonly errorMessage = signal('');
  protected readonly isLoading = signal(false);
  protected readonly hasMore = signal(false);

  constructor() {
    this.load();
  }

  protected label(entry: AuditEntry): string {
    return AUDIT_ACTION_LABELS[entry.action] ?? entry.action;
  }

  protected load(): void {
    const current = this.entries();
    const before = current.length > 0 ? current[current.length - 1].occurredAtUtc : null;
    this.isLoading.set(true);
    this.errorMessage.set('');
    this.api.listAudit(PAGE_SIZE, before).subscribe({
      next: (page) => {
        this.entries.set([...current, ...page]);
        this.hasMore.set(page.length === PAGE_SIZE);
        this.isLoading.set(false);
      },
      error: (error) => {
        this.errorMessage.set(describeApiError(error, 'The activity could not be loaded.'));
        this.isLoading.set(false);
      },
    });
  }
}
