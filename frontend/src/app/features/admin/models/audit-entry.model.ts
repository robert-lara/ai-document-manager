import { AuditAction } from './audit-action.enum';

export interface AuditEntry {
  id: string;
  occurredAtUtc: string;
  userEmail: string;
  userDisplayName: string;
  action: AuditAction;
  documentId: string;
  documentName: string;
}
