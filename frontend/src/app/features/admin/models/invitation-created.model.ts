import { UserRole } from '../../../common/user-role.enum';

export interface InvitationCreated {
  id: string;
  email: string;
  role: UserRole;
  token: string;
  expiresAtUtc: string;
  emailSent: boolean;
}
