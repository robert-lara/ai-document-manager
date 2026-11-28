import { UserRole } from './user-role.enum';

export interface CurrentUser {
  id: string;
  email: string;
  displayName: string;
  role: UserRole;
  mustSetUpTwoFactor: boolean;
}
