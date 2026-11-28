import { Pipe, PipeTransform } from '@angular/core';
import { UserRole } from './user-role.enum';

const ROLE_LABELS: Record<UserRole, string> = {
  [UserRole.User]: 'User',
  [UserRole.Admin]: 'Admin',
  [UserRole.SystemAdmin]: 'System Admin',
};

@Pipe({ name: 'roleLabel' })
export class RoleLabelPipe implements PipeTransform {
  transform(role: UserRole): string {
    return ROLE_LABELS[role];
  }
}
