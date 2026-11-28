import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environment/environment';
import { UserRole } from '../../../common/user-role.enum';
import { AdminDocument } from '../models/admin-document.model';
import { AdminUser } from '../models/admin-user.model';
import { DocumentGrant } from '../models/document-grant.model';
import { GrantFlags } from '../models/grant-flags.model';
import { InvitationCreated } from '../models/invitation-created.model';
import { Invitation } from '../models/invitation.model';

@Injectable({ providedIn: 'root' })
export class AdminApiService {
  private readonly http = inject(HttpClient);
  private readonly usersUrl = `${environment.apiBaseUrl}/users`;
  private readonly invitationsUrl = `${environment.apiBaseUrl}/invitations`;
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

  listInvitations(): Observable<Invitation[]> {
    return this.http.get<Invitation[]>(this.invitationsUrl);
  }

  createInvitation(email: string, role: UserRole): Observable<InvitationCreated> {
    return this.http.post<InvitationCreated>(this.invitationsUrl, { email, role });
  }

  revokeInvitation(invitationId: string): Observable<void> {
    return this.http.delete<void>(`${this.invitationsUrl}/${invitationId}`);
  }

  listAllDocuments(): Observable<AdminDocument[]> {
    return this.http.get<AdminDocument[]>(`${this.documentsUrl}/all`);
  }

  listGrants(documentId: string): Observable<DocumentGrant[]> {
    return this.http.get<DocumentGrant[]>(`${this.documentsUrl}/${documentId}/grants`);
  }

  setGrant(documentId: string, userId: string, flags: GrantFlags): Observable<void> {
    return this.http.put<void>(`${this.documentsUrl}/${documentId}/grants/${userId}`, flags);
  }
}
