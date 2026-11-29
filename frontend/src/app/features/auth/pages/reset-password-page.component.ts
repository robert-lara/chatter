import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, input, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { AuthService } from '../../../common/services/auth.service';
import { readApiError } from '../../../common/utils/read-api-error.util';

const MINIMUM_PASSWORD_LENGTH = 10;

@Component({
  selector: 'app-reset-password-page',
  imports: [ReactiveFormsModule, RouterLink],
  template: `
    <main class="auth">
      <form class="card" [formGroup]="form" (ngSubmit)="reset()">
        <h1>Choose a new password</h1>
        <p class="subtle">For {{ email() }}</p>

        <div class="field">
          <label for="password">New password</label>
          <input id="password" type="password" autocomplete="new-password" formControlName="password" />
          <span class="subtle">At least {{ minimumPasswordLength }} characters.</span>
        </div>

        @if (errorMessage()) {
          <p class="notice error" role="alert">{{ errorMessage() }}</p>
        }

        <button type="submit" [disabled]="form.invalid || isBusy()">
          {{ isBusy() ? 'Saving...' : 'Save new password' }}
        </button>
        <a class="subtle" routerLink="/forgot-password">Send me a new link</a>
      </form>
    </main>
  `,
})
export class ResetPasswordPageComponent {
  private readonly authService = inject(AuthService);
  private readonly formBuilder = inject(FormBuilder);
  private readonly router = inject(Router);

  readonly email = input.required<string>();
  readonly token = input.required<string>();

  protected readonly minimumPasswordLength = MINIMUM_PASSWORD_LENGTH;
  protected readonly errorMessage = signal('');
  protected readonly isBusy = signal(false);

  protected readonly form = this.formBuilder.nonNullable.group({
    password: ['', [Validators.required, Validators.minLength(MINIMUM_PASSWORD_LENGTH)]],
  });

  protected reset(): void {
    if (this.form.invalid || this.isBusy()) {
      return;
    }

    this.isBusy.set(true);
    this.errorMessage.set('');
    const request = { email: this.email(), token: this.token(), newPassword: this.form.getRawValue().password };
    this.authService.resetPassword(request).subscribe({
      next: () => void this.router.navigate(['/login']),
      error: (error: HttpErrorResponse) => {
        this.isBusy.set(false);
        this.errorMessage.set(readApiError(error, 'Could not reset the password.'));
      },
    });
  }
}
