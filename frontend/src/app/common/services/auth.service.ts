import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Injectable, computed, inject, signal } from '@angular/core';
import { Observable, catchError, firstValueFrom, of, tap } from 'rxjs';
import { environment } from '../../environment/environment';
import { AcceptInvitationRequest } from '../models/accept-invitation-request.model';
import { CurrentUser } from '../models/current-user.model';
import { ForgotPasswordRequest } from '../models/forgot-password-request.model';
import { LoginRequest } from '../models/login-request.model';
import { LoginResponse } from '../models/login-response.model';
import { ResetPasswordRequest } from '../models/reset-password-request.model';
import { TwoFactorCodeRequest } from '../models/two-factor-code-request.model';
import { User } from '../models/user.model';

@Injectable({ providedIn: 'root' })
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly authUrl = `${environment.apiUrl}/api/auth`;
  private readonly signedInUser = signal<User | null>(null);
  private readonly needsTwoFactorSetup = signal(false);
  private hasLoaded = false;

  readonly user = this.signedInUser.asReadonly();
  readonly requiresTwoFactorSetup = this.needsTwoFactorSetup.asReadonly();
  readonly isAdmin = computed(() => this.signedInUser()?.role === 'Admin');

  async load(): Promise<User | null> {
    if (!this.hasLoaded) {
      const current = await firstValueFrom(
        this.http.get<CurrentUser>(`${this.authUrl}/me`).pipe(
          catchError((error: HttpErrorResponse) => {
            if (error.status === 401) {
              return of(null);
            }

            throw error;
          }),
        ),
      );
      this.signedInUser.set(current);
      this.needsTwoFactorSetup.set(current?.requiresTwoFactorSetup ?? false);
      this.hasLoaded = true;
    }

    return this.signedInUser();
  }

  reload(): Promise<User | null> {
    this.hasLoaded = false;
    return this.load();
  }

  login(request: LoginRequest): Observable<LoginResponse> {
    return this.http.post<LoginResponse>(`${this.authUrl}/login`, request).pipe(
      tap((response) => {
        if (response.user) {
          this.start(response.user);
        }
      }),
    );
  }

  completeTwoFactorLogin(request: TwoFactorCodeRequest): Observable<LoginResponse> {
    return this.http
      .post<LoginResponse>(`${this.authUrl}/login/two-factor`, request)
      .pipe(tap((response) => this.start(response.user!)));
  }

  completeRecoveryCodeLogin(request: TwoFactorCodeRequest): Observable<LoginResponse> {
    return this.http
      .post<LoginResponse>(`${this.authUrl}/login/recovery-code`, request)
      .pipe(tap((response) => this.start(response.user!)));
  }

  forgotPassword(request: ForgotPasswordRequest): Observable<void> {
    return this.http.post<void>(`${this.authUrl}/forgot-password`, request);
  }

  resetPassword(request: ResetPasswordRequest): Observable<void> {
    return this.http.post<void>(`${this.authUrl}/reset-password`, request);
  }

  acceptInvitation(request: AcceptInvitationRequest): Observable<User> {
    return this.http
      .post<User>(`${environment.apiUrl}/api/invitations/accept`, request)
      .pipe(tap((user) => this.start(user)));
  }

  logout(): Observable<void> {
    return this.http.post<void>(`${this.authUrl}/logout`, {}).pipe(tap(() => this.clear()));
  }

  clear(): void {
    this.signedInUser.set(null);
    this.needsTwoFactorSetup.set(false);
    this.hasLoaded = true;
  }

  private start(user: User): void {
    this.signedInUser.set(user);
    this.hasLoaded = false;
  }
}
