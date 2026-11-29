import { User } from './user.model';

export interface LoginResponse {
  requiresTwoFactor: boolean;
  user: User | null;
}
