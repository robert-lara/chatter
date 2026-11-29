import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { environment } from '../../../environment/environment';
import { RecoveryCodes } from '../models/recovery-codes.model';
import { TwoFactorSetup } from '../models/two-factor-setup.model';
import { TwoFactorStatus } from '../models/two-factor-status.model';

@Injectable({ providedIn: 'root' })
export class TwoFactorService {
  private readonly http = inject(HttpClient);
  private readonly twoFactorUrl = `${environment.apiUrl}/api/auth/two-factor`;

  getStatus(): Observable<TwoFactorStatus> {
    return this.http.get<TwoFactorStatus>(this.twoFactorUrl);
  }

  beginSetup(): Observable<TwoFactorSetup> {
    return this.http.post<TwoFactorSetup>(`${this.twoFactorUrl}/setup`, {});
  }

  enable(code: string): Observable<RecoveryCodes> {
    return this.http.post<RecoveryCodes>(`${this.twoFactorUrl}/enable`, { code });
  }

  disable(password: string): Observable<void> {
    return this.http.post<void>(`${this.twoFactorUrl}/disable`, { password });
  }
}
