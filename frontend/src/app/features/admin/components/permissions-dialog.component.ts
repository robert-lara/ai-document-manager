import { Component, computed, inject, input, output, signal } from '@angular/core';
import { forkJoin } from 'rxjs';
import { describeApiError } from '../../../common/api-error-message.util';
import { AdminDocument } from '../models/admin-document.model';
import { AdminUser } from '../models/admin-user.model';
import { DocumentGrant } from '../models/document-grant.model';
import { GrantFlags } from '../models/grant-flags.model';
import { GrantPermission } from '../models/grant-permission.enum';
import { AdminApiService } from '../services/admin-api.service';

@Component({
  selector: 'app-permissions-dialog',
  host: { '(document:keydown.escape)': 'closed.emit()' },
  template: `
    <div class="backdrop" (click)="closed.emit()" role="presentation">
      <div
        class="dialog card"
        role="dialog"
        aria-modal="true"
        aria-labelledby="permissions-title"
        (click)="$event.stopPropagation()"
      >
        <h2 id="permissions-title">Permissions for “{{ document().name }}”</h2>
        <p class="dialog__hint">
          Owned by {{ document().ownerEmail }}. <strong>View</strong> shows it in their lists, <strong>Read</strong> lets
          them open, search and ask the assistant about it, <strong>Delete</strong> lets them remove it.
        </p>

        @if (errorMessage()) {
          <p class="banner" role="alert">{{ errorMessage() }}</p>
        }

        @if (isLoading()) {
          <p class="muted">Loading…</p>
        } @else {
          @if (grants().length === 0) {
            <p class="muted">Nobody else has access yet.</p>
          } @else {
            <table class="grants">
              <thead>
                <tr>
                  <th scope="col">Person</th>
                  <th scope="col">View</th>
                  <th scope="col">Read</th>
                  <th scope="col">Delete</th>
                </tr>
              </thead>
              <tbody>
                @for (grant of grants(); track grant.userId) {
                  <tr>
                    <td>
                      <span class="grants__name">{{ grant.displayName }}</span>
                      <span class="grants__email">{{ grant.email }}</span>
                    </td>
                    @for (permission of permissions; track permission.key) {
                      <td>
                        <input
                          type="checkbox"
                          [checked]="grant[permission.key]"
                          [attr.aria-label]="permission.label + ' for ' + grant.email"
                          [disabled]="isBusy()"
                          (change)="toggle(grant, permission.key, $event)"
                        />
                      </td>
                    }
                  </tr>
                }
              </tbody>
            </table>
          }

          @if (candidates().length > 0) {
            <div class="add">
              <label class="visually-hidden" for="grant-user">Add a person</label>
              <select id="grant-user" class="text-input" (change)="chooseCandidate($event)">
                <option value="" [selected]="selectedUserId() === ''">Add a person…</option>
                @for (user of candidates(); track user.id) {
                  <option [value]="user.id">{{ user.displayName }} ({{ user.email }})</option>
                }
              </select>
              <button type="button" class="button" [disabled]="selectedUserId() === '' || isBusy()" (click)="addSelected()">
                Add with View
              </button>
            </div>
          }
        }

        <footer class="dialog__footer">
          <button type="button" class="button button--primary" (click)="closed.emit()">Done</button>
        </footer>
      </div>
    </div>
  `,
  styles: `
    .backdrop {
      position: fixed;
      inset: 0;
      z-index: 20;
      display: grid;
      place-items: center;
      padding: 1rem;
      background: rgb(10 12 20 / 55%);
    }

    .dialog {
      display: flex;
      flex-direction: column;
      gap: 0.75rem;
      width: min(36rem, 100%);
      max-height: min(40rem, 90vh);
      padding: 1.25rem;
      overflow-y: auto;
    }

    .dialog__hint,
    .muted {
      margin: 0;
      color: var(--text-muted);
      font-size: 0.9rem;
    }

    .banner {
      margin: 0;
    }

    .grants {
      width: 100%;
      border-collapse: collapse;
    }

    .grants th,
    .grants td {
      padding: 0.5rem 0.4rem;
      border-bottom: 1px solid var(--border);
      text-align: center;
    }

    .grants th:first-child,
    .grants td:first-child {
      text-align: left;
    }

    .grants__name {
      display: block;
      font-weight: 600;
    }

    .grants__email {
      color: var(--text-muted);
      font-size: 0.8rem;
    }

    .add {
      display: flex;
      gap: 0.5rem;
    }

    .add .text-input {
      min-width: 0;
    }

    .dialog__footer {
      display: flex;
      justify-content: flex-end;
    }
  `,
})
export class PermissionsDialogComponent {
  readonly document = input.required<AdminDocument>();
  readonly closed = output<void>();

  private readonly api = inject(AdminApiService);

  protected readonly permissions = [
    { key: GrantPermission.View, label: 'View' },
    { key: GrantPermission.Read, label: 'Read' },
    { key: GrantPermission.Delete, label: 'Delete' },
  ];
  protected readonly grants = signal<DocumentGrant[]>([]);
  protected readonly users = signal<AdminUser[]>([]);
  protected readonly selectedUserId = signal('');
  protected readonly isLoading = signal(true);
  protected readonly isBusy = signal(false);
  protected readonly errorMessage = signal('');
  protected readonly candidates = computed(() => {
    const granted = new Set(this.grants().map((grant) => grant.userId));
    return this.users().filter((user) => user.isActive && user.id !== this.document().ownerId && !granted.has(user.id));
  });

  constructor() {
    queueMicrotask(() => this.load());
  }

  protected chooseCandidate(event: Event): void {
    this.selectedUserId.set((event.target as HTMLSelectElement).value);
  }

  protected addSelected(): void {
    const user = this.users().find((candidate) => candidate.id === this.selectedUserId());

    if (!user) {
      return;
    }

    const flags: GrantFlags = { canView: true, canRead: false, canDelete: false };
    this.save(user.id, flags, () => {
      this.grants.update((current) => [...current, { userId: user.id, email: user.email, displayName: user.displayName, ...flags }]);
      this.selectedUserId.set('');
    });
  }

  protected toggle(grant: DocumentGrant, permission: GrantPermission, event: Event): void {
    const checked = (event.target as HTMLInputElement).checked;
    const flags: GrantFlags = { canView: grant.canView, canRead: grant.canRead, canDelete: grant.canDelete };
    flags[permission] = checked;

    this.save(
      grant.userId,
      flags,
      () => {
        const nothingLeft = !flags.canView && !flags.canRead && !flags.canDelete;
        this.grants.update((current) =>
          nothingLeft
            ? current.filter((item) => item.userId !== grant.userId)
            : current.map((item) => (item.userId === grant.userId ? { ...item, ...flags } : item)),
        );
      },
      () => this.grants.update((current) => [...current]),
    );
  }

  private save(userId: string, flags: GrantFlags, onSuccess: () => void, onFailure?: () => void): void {
    this.isBusy.set(true);
    this.errorMessage.set('');
    this.api.setGrant(this.document().id, userId, flags).subscribe({
      next: () => {
        onSuccess();
        this.isBusy.set(false);
      },
      error: (error) => {
        this.errorMessage.set(describeApiError(error, 'The permission could not be saved.'));
        onFailure?.();
        this.isBusy.set(false);
      },
    });
  }

  private load(): void {
    forkJoin({ grants: this.api.listGrants(this.document().id), users: this.api.listUsers() }).subscribe({
      next: ({ grants, users }) => {
        this.grants.set(grants);
        this.users.set(users);
        this.isLoading.set(false);
      },
      error: (error) => {
        this.errorMessage.set(describeApiError(error, 'The permissions could not be loaded.'));
        this.isLoading.set(false);
      },
    });
  }
}
