import { AuditAction } from './audit-action.enum';

export const AUDIT_ACTION_LABELS: Record<AuditAction, string> = {
  [AuditAction.Uploaded]: 'Uploaded',
  [AuditAction.Downloaded]: 'Downloaded',
  [AuditAction.ReadByAssistant]: 'Read by the AI assistant',
  [AuditAction.ReadByClaude]: 'Read by Claude',
  [AuditAction.Deleted]: 'Deleted',
  [AuditAction.UploadedByClaude]: 'Uploaded by Claude',
  [AuditAction.DeletedByClaude]: 'Deleted by Claude',
};
