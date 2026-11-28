import { UserRole } from '../../../common/user-role.enum';

export interface AdminUser {
  id: string;
  email: string;
  displayName: string;
  role: UserRole;
  isActive: boolean;
  twoFactorEnabled: boolean;
  createdAtUtc: string;
}
