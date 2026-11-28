import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environment/environment';
import { PagedList } from '../../../common/paged-list.model';
import { pageParams } from '../../../common/page-params.util';
import { PagePosition } from '../../../common/page-position.model';
import { UserRole } from '../../../common/user-role.enum';
import { AdminDocument } from '../models/admin-document.model';
import { AuditEntry } from '../models/audit-entry.model';
import { AdminUser } from '../models/admin-user.model';
import { DocumentGrant } from '../models/document-grant.model';
import { GrantFlags } from '../models/grant-flags.model';
import { SecuritySettings } from '../models/security-settings.model';
import { InvitationCreated } from '../models/invitation-created.model';
import { Invitation } from '../models/invitation.model';

@Injectable({ providedIn: 'root' })
export class AdminApiService {
  private readonly http = inject(HttpClient);
  private readonly usersUrl = `${environment.apiBaseUrl}/users`;
  private readonly invitationsUrl = `${environment.apiBaseUrl}/invitations`;
  private readonly auditUrl = `${environment.apiBaseUrl}/audit`;
  private readonly settingsUrl = `${environment.apiBaseUrl}/settings/security`;
  private readonly documentsUrl = `${environment.apiBaseUrl}/documents`;

  listUsers(): Observable<AdminUser[]> {
    return this.http.get<AdminUser[]>(this.usersUrl);
  }

  changeRole(userId: string, role: UserRole): Observable<void> {
    return this.http.put<void>(`${this.usersUrl}/${userId}/role`, { role });
  }

  setActive(userId: string, isActive: boolean): Observable<void> {
    return this.http.put<void>(`${this.usersUrl}/${userId}/active`, { isActive });
  }

  resetTwoFactor(userId: string): Observable<void> {
    return this.http.post<void>(`${this.usersUrl}/${userId}/two-factor/reset`, {});
  }

  getSecuritySettings(): Observable<SecuritySettings> {
    return this.http.get<SecuritySettings>(this.settingsUrl);
  }

  saveSecuritySettings(settings: SecuritySettings): Observable<void> {
    return this.http.put<void>(this.settingsUrl, settings);
  }

  listAudit(take: number, before: string | null): Observable<AuditEntry[]> {
    const params = before ? new HttpParams().set('take', take).set('before', before) : new HttpParams().set('take', take);

    return this.http.get<AuditEntry[]>(this.auditUrl, { params });
  }

  listInvitations(): Observable<Invitation[]> {
    return this.http.get<Invitation[]>(this.invitationsUrl);
  }

  createInvitation(email: string, role: UserRole): Observable<InvitationCreated> {
    return this.http.post<InvitationCreated>(this.invitationsUrl, { email, role });
  }

  revokeInvitation(invitationId: string): Observable<void> {
    return this.http.delete<void>(`${this.invitationsUrl}/${invitationId}`);
  }

  listAllDocuments(position: PagePosition): Observable<PagedList<AdminDocument>> {
    return this.http.get<PagedList<AdminDocument>>(`${this.documentsUrl}/all`, { params: pageParams(position) });
  }

  listGrants(documentId: string): Observable<DocumentGrant[]> {
    return this.http.get<DocumentGrant[]>(`${this.documentsUrl}/${documentId}/grants`);
  }

  setGrant(documentId: string, userId: string, flags: GrantFlags): Observable<void> {
    return this.http.put<void>(`${this.documentsUrl}/${documentId}/grants/${userId}`, flags);
  }
}
