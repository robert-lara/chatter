import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environment/environment';
import { User } from '../../../common/models/user.model';
import { UserRole } from '../../../common/models/user-role.model';
import { CreateInvitationRequest } from '../models/create-invitation-request.model';
import { InvitationLink } from '../models/invitation-link.model';

@Injectable({ providedIn: 'root' })
export class UsersService {
  private readonly http = inject(HttpClient);
  private readonly usersUrl = `${environment.apiUrl}/api/users`;

  listUsers(): Observable<User[]> {
    return this.http.get<User[]>(this.usersUrl);
  }

  invite(request: CreateInvitationRequest): Observable<InvitationLink> {
    return this.http.post<InvitationLink>(`${environment.apiUrl}/api/invitations`, request);
  }

  changeRole(userId: string, role: UserRole): Observable<void> {
    return this.http.put<void>(`${this.usersUrl}/${userId}/role`, { role });
  }

  setActive(userId: string, isActive: boolean): Observable<void> {
    return this.http.put<void>(`${this.usersUrl}/${userId}/active`, { isActive });
  }
}
