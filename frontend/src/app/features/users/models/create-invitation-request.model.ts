import { UserRole } from '../../../common/models/user-role.model';

export interface CreateInvitationRequest {
  email: string;
  role: UserRole;
}
