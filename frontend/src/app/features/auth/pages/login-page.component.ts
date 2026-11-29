import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, input, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { Observable } from 'rxjs';
import { LoginResponse } from '../../../common/models/login-response.model';
import { AuthService } from '../../../common/services/auth.service';
import { readApiError } from '../../../common/utils/read-api-error.util';
import { safeReturnUrl } from '../../../common/utils/safe-return-url.util';

@Component({
  selector: 'app-login-page',
  imports: [ReactiveFormsModule, RouterLink],
  template: `
    <main class="auth">
      @if (step() === 'password') {
        <form class="card" [formGroup]="form" (ngSubmit)="signIn()">
          <h1>Sign in</h1>
          <p class="subtle">Welcome back to Chatter.</p>

          <div class="field">
            <label for="email">Email</label>
            <input id="email" type="email" autocomplete="username" formControlName="email" />
          </div>
          <div class="field">
            <label for="password">Password</label>
            <input id="password" type="password" autocomplete="current-password" formControlName="password" />
          </div>

          @if (errorMessage()) {
            <p class="notice error" role="alert">{{ errorMessage() }}</p>
          }

          <button type="submit" [disabled]="form.invalid || isBusy()">
            {{ isBusy() ? 'Signing in...' : 'Sign in' }}
          </button>
          <a class="subtle" routerLink="/forgot-password">Forgot your password?</a>
        </form>
      } @else {
        <form class="card" [formGroup]="codeForm" (ngSubmit)="verify()">
          <h1>Two-factor sign-in</h1>
          <p class="subtle">
            {{
              step() === 'code'
                ? 'Enter the 6-digit code from your authenticator app.'
                : 'Enter one of your recovery codes.'
            }}
          </p>

          <div class="field">
            <label for="code">{{ step() === 'code' ? 'Code' : 'Recovery code' }}</label>
            <input id="code" type="text" autocomplete="one-time-code" formControlName="code" />
          </div>

          @if (errorMessage()) {
            <p class="notice error" role="alert">{{ errorMessage() }}</p>
          }

          <button type="submit" [disabled]="codeForm.invalid || isBusy()">
            {{ isBusy() ? 'Checking...' : 'Continue' }}
          </button>
          <a class="subtle" href="#" (click)="toggleRecovery($event)">
            {{ step() === 'code' ? 'Use a recovery code instead' : 'Use my authenticator app instead' }}
          </a>
        </form>
      }
    </main>
  `,
})
export class LoginPageComponent {
  private readonly authService = inject(AuthService);
  private readonly formBuilder = inject(FormBuilder);
  private readonly router = inject(Router);

  readonly returnUrl = input<string>();

  protected readonly step = signal<'password' | 'code' | 'recovery'>('password');
  protected readonly errorMessage = signal('');
  protected readonly isBusy = signal(false);

  protected readonly form = this.formBuilder.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    password: ['', Validators.required],
  });
  protected readonly codeForm = this.formBuilder.nonNullable.group({
    code: ['', Validators.required],
  });

  protected signIn(): void {
    if (this.form.invalid || this.isBusy()) {
      return;
    }

    this.submit(this.authService.login(this.form.getRawValue()), 'Could not sign in.');
  }

  protected verify(): void {
    if (this.codeForm.invalid || this.isBusy()) {
      return;
    }

    const request = this.codeForm.getRawValue();
    const call =
      this.step() === 'code'
        ? this.authService.completeTwoFactorLogin(request)
        : this.authService.completeRecoveryCodeLogin(request);
    this.submit(call, 'Could not check that code.');
  }

  protected toggleRecovery(event: Event): void {
    event.preventDefault();
    this.step.update((step) => (step === 'code' ? 'recovery' : 'code'));
    this.codeForm.reset();
    this.errorMessage.set('');
  }

  private submit(call: Observable<LoginResponse>, fallback: string): void {
    this.isBusy.set(true);
    this.errorMessage.set('');
    call.subscribe({
      next: (response) => {
        this.isBusy.set(false);

        if (response.requiresTwoFactor) {
          this.step.set('code');
          return;
        }

        void this.router.navigateByUrl(safeReturnUrl(this.returnUrl()));
      },
      error: (error: HttpErrorResponse) => {
        this.isBusy.set(false);
        this.errorMessage.set(readApiError(error, fallback));
      },
    });
  }
}
