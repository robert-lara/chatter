import { HttpErrorResponse } from '@angular/common/http';
import { Component, inject, input, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { AuthService } from '../../../common/services/auth.service';
import { readApiError } from '../../../common/utils/read-api-error.util';

const MINIMUM_PASSWORD_LENGTH = 12;

@Component({
  selector: 'app-accept-invitation-page',
  imports: [ReactiveFormsModule],
  template: `
    <main class="auth">
      <form class="card" [formGroup]="form" (ngSubmit)="accept()">
        <h1>Join Chatter</h1>
        <p class="subtle">Choose a password to finish creating your account.</p>

        <div class="field">
          <label for="password">Password</label>
          <input id="password" type="password" autocomplete="new-password" formControlName="password" />
          <span class="subtle">At least {{ minimumPasswordLength }} characters.</span>
        </div>

        @if (errorMessage()) {
          <p class="notice error" role="alert">{{ errorMessage() }}</p>
        }

        <button type="submit" [disabled]="form.invalid || isBusy()">
          {{ isBusy() ? 'Creating...' : 'Create my account' }}
        </button>
      </form>
    </main>
  `,
})
export class AcceptInvitationPageComponent {
  private readonly authService = inject(AuthService);
  private readonly formBuilder = inject(FormBuilder);
  private readonly router = inject(Router);

  readonly token = input.required<string>();

  protected readonly minimumPasswordLength = MINIMUM_PASSWORD_LENGTH;
  protected readonly errorMessage = signal('');
  protected readonly isBusy = signal(false);

  protected readonly form = this.formBuilder.nonNullable.group({
    password: ['', [Validators.required, Validators.minLength(MINIMUM_PASSWORD_LENGTH)]],
  });

  protected accept(): void {
    if (this.form.invalid || this.isBusy()) {
      return;
    }

    this.isBusy.set(true);
    this.errorMessage.set('');
    this.authService.acceptInvitation({ token: this.token(), password: this.form.getRawValue().password }).subscribe({
      next: () => void this.router.navigate(['/chats']),
      error: (error: HttpErrorResponse) => {
        this.isBusy.set(false);
        this.errorMessage.set(readApiError(error, 'Could not accept the invitation.'));
      },
    });
  }
}
