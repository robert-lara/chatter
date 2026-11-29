import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../../common/services/auth.service';
import { readApiError } from '../../../common/utils/read-api-error.util';

@Component({
  selector: 'app-forgot-password-page',
  imports: [ReactiveFormsModule, RouterLink],
  template: `
    <main class="auth">
      <form class="card" [formGroup]="form" (ngSubmit)="send()">
        <h1>Forgot your password?</h1>
        <p class="subtle">Enter your email and we will send you a link to choose a new one.</p>

        <div class="field">
          <label for="email">Email</label>
          <input id="email" type="email" autocomplete="username" formControlName="email" />
        </div>

        @if (isSent()) {
          <p class="notice success" role="status">If that email has an account, a reset link is on its way. It works for 2 hours.</p>
        }
        @if (errorMessage()) {
          <p class="notice error" role="alert">{{ errorMessage() }}</p>
        }

        <button type="submit" [disabled]="form.invalid || isBusy()">
          {{ isBusy() ? 'Sending...' : 'Send reset link' }}
        </button>
        <a class="subtle" routerLink="/login">Back to sign in</a>
      </form>
    </main>
  `,
})
export class ForgotPasswordPageComponent {
  private readonly authService = inject(AuthService);
  private readonly formBuilder = inject(FormBuilder);

  protected readonly errorMessage = signal('');
  protected readonly isBusy = signal(false);
  protected readonly isSent = signal(false);

  protected readonly form = this.formBuilder.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
  });

  protected send(): void {
    if (this.form.invalid || this.isBusy()) {
      return;
    }

    this.isBusy.set(true);
    this.errorMessage.set('');
    this.isSent.set(false);
    this.authService.forgotPassword(this.form.getRawValue()).subscribe({
      next: () => {
        this.isBusy.set(false);
        this.isSent.set(true);
      },
      error: (error: HttpErrorResponse) => {
        this.isBusy.set(false);
        this.errorMessage.set(readApiError(error, 'Could not send the reset link.'));
      },
    });
  }
}
