import { UserRole } from '../../../common/user-role.enum';

export interface Invitation {
  id: string;
  email: string;
  role: UserRole;
  createdAtUtc: string;
  expiresAtUtc: string;
}
