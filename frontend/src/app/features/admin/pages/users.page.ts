import { Component, computed, inject, signal } from '@angular/core';
import { DatePipe } from '@angular/common';
import { forkJoin } from 'rxjs';
import { describeApiError } from '../../../common/api-error-message.util';
import { AuthService } from '../../../common/auth.service';
import { RoleLabelPipe } from '../../../common/role-label.pipe';
import { UserRole } from '../../../common/user-role.enum';
import { AdminTabsComponent } from '../components/admin-tabs.component';
import { AdminUser } from '../models/admin-user.model';
import { Invitation } from '../models/invitation.model';
import { AdminApiService } from '../services/admin-api.service';

const ACCEPT_INVITATION_PATH = '/auth/accept-invitation';

@Component({
  selector: 'app-users-page',
  imports: [AdminTabsComponent, DatePipe, RoleLabelPipe],
  templateUrl: './users.page.html',
  styleUrl: './users.page.css',
})
export class UsersPage {
  private readonly api = inject(AdminApiService);
  protected readonly auth = inject(AuthService);

  protected readonly users = signal<AdminUser[]>([]);
  protected readonly invitations = signal<Invitation[]>([]);
  protected readonly inviteEmail = signal('');
  protected readonly inviteRole = signal(UserRole.User);
  protected readonly createdLink = signal<{ email: string; link: string; emailSent: boolean } | null>(null);
  protected readonly copied = signal(false);
  protected readonly errorMessage = signal('');
  protected readonly allRoles = [UserRole.User, UserRole.Admin, UserRole.SystemAdmin];
  protected readonly invitableRoles = computed(() => (this.auth.isSystemAdmin() ? this.allRoles : [UserRole.User]));
  protected readonly canInvite = computed(() => this.inviteEmail().trim().length > 0);

  constructor() {
    this.reload();
  }

  protected updateInviteEmail(event: Event): void {
    this.inviteEmail.set((event.target as HTMLInputElement).value);
  }

  protected updateInviteRole(event: Event): void {
    this.inviteRole.set((event.target as HTMLSelectElement).value as UserRole);
  }

  protected invite(event: Event): void {
    event.preventDefault();
    this.errorMessage.set('');
    this.copied.set(false);
    this.api.createInvitation(this.inviteEmail().trim(), this.inviteRole()).subscribe({
      next: (created) => {
        const link = `${window.location.origin}${ACCEPT_INVITATION_PATH}?token=${encodeURIComponent(created.token)}`;
        this.createdLink.set({ email: created.email, link, emailSent: created.emailSent });
        this.inviteEmail.set('');
        this.reload();
      },
      error: (error) => this.errorMessage.set(describeApiError(error, 'The invitation could not be created.')),
    });
  }

  protected copyLink(link: string): void {
    void navigator.clipboard.writeText(link).then(() => this.copied.set(true));
  }

  protected revoke(invitation: Invitation): void {
    this.act(this.api.revokeInvitation(invitation.id), 'The invitation could not be revoked.');
  }

  protected changeRole(user: AdminUser, event: Event): void {
    const role = (event.target as HTMLSelectElement).value as UserRole;
    this.act(this.api.changeRole(user.id, role), 'The role could not be changed.');
  }

  protected toggleActive(user: AdminUser): void {
    this.act(this.api.setActive(user.id, !user.isActive), 'The account could not be updated.');
  }

  protected resetTwoFactor(user: AdminUser): void {
    if (window.confirm(`Reset two-factor sign-in for ${user.email}? They can set it up again after signing in.`)) {
      this.act(this.api.resetTwoFactor(user.id), 'Two-factor sign-in could not be reset.');
    }
  }

  protected isSelf(user: AdminUser): boolean {
    return user.id === this.auth.currentUser()?.id;
  }

  private act(action: ReturnType<AdminApiService['revokeInvitation']>, failureMessage: string): void {
    this.errorMessage.set('');
    action.subscribe({
      next: () => this.reload(),
      error: (error) => {
        this.errorMessage.set(describeApiError(error, failureMessage));
        this.reload();
      },
    });
  }

  private reload(): void {
    forkJoin({ users: this.api.listUsers(), invitations: this.api.listInvitations() }).subscribe({
      next: ({ users, invitations }) => {
        this.users.set(users);
        this.invitations.set(invitations);
      },
      error: (error) => this.errorMessage.set(describeApiError(error, 'The people list could not be loaded.')),
    });
  }
}
