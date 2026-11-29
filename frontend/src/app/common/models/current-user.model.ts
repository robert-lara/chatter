import { User } from './user.model';

export interface CurrentUser extends User {
  requiresTwoFactorSetup: boolean;
}
