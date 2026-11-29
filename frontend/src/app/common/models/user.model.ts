import { UserRole } from './user-role.model';

export interface User {
  id: string;
  email: string;
  role: UserRole;
  isActive: boolean;
  isTwoFactorEnabled: boolean;
  createdAtUtc: string;
}
