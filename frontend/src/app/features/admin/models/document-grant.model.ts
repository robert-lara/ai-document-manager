export interface DocumentGrant {
  userId: string;
  email: string;
  displayName: string;
  canView: boolean;
  canRead: boolean;
  canDelete: boolean;
}
