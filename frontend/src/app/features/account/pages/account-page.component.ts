import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router } from '@angular/router';
import { Observable } from 'rxjs';
import QRCode from 'qrcode';
import { AuthService } from '../../../common/services/auth.service';
import { readApiError } from '../../../common/utils/read-api-error.util';
import { TwoFactorSetup } from '../models/two-factor-setup.model';
import { TwoFactorStatus } from '../models/two-factor-status.model';
import { TwoFactorService } from '../services/two-factor.service';

@Component({
  selector: 'app-account-page',
  imports: [ReactiveFormsModule],
  templateUrl: './account-page.component.html',
  styleUrl: './account-page.component.css',
})
export class AccountPageComponent implements OnInit {
  private readonly twoFactorService = inject(TwoFactorService);
  private readonly formBuilder = inject(FormBuilder);
  private readonly router = inject(Router);
  protected readonly authService = inject(AuthService);

  protected readonly status = signal<TwoFactorStatus | null>(null);
  protected readonly setup = signal<TwoFactorSetup | null>(null);
  protected readonly qrImage = signal('');
  protected readonly recoveryCodes = signal<string[]>([]);
  protected readonly isTurningOff = signal(false);
  protected readonly isBusy = signal(false);
  protected readonly errorMessage = signal('');

  protected readonly codeForm = this.formBuilder.nonNullable.group({
    code: ['', [Validators.required, Validators.minLength(6)]],
  });
  protected readonly passwordForm = this.formBuilder.nonNullable.group({
    password: ['', Validators.required],
  });

  ngOnInit(): void {
    this.loadStatus();
  }

  protected beginSetup(): void {
    this.run(this.twoFactorService.beginSetup(), async (setup) => {
      this.setup.set(setup);
      this.qrImage.set(await QRCode.toDataURL(setup.otpAuthUri, { margin: 1, width: 200 }));
    });
  }

  protected enable(): void {
    if (this.codeForm.invalid) {
      return;
    }

    this.run(this.twoFactorService.enable(this.codeForm.getRawValue().code), (result) => {
      this.recoveryCodes.set(result.codes);
      this.setup.set(null);
      this.codeForm.reset();
    });
  }

  protected finishSetup(): void {
    this.recoveryCodes.set([]);
    void this.authService.reload().then(() => {
      this.loadStatus();
      void this.router.navigate(['/chats']);
    });
  }

  protected disable(): void {
    if (this.passwordForm.invalid) {
      return;
    }

    this.run(this.twoFactorService.disable(this.passwordForm.getRawValue().password), () => {
      this.isTurningOff.set(false);
      this.passwordForm.reset();
      this.loadStatus();
    });
  }

  protected cancelSetup(): void {
    this.setup.set(null);
    this.codeForm.reset();
    this.errorMessage.set('');
  }

  private loadStatus(): void {
    this.twoFactorService.getStatus().subscribe({
      next: (status) => this.status.set(status),
      error: () => this.errorMessage.set('Could not load your security settings.'),
    });
  }

  private run<T>(request: Observable<T>, onSuccess: (value: T) => void | Promise<void>): void {
    this.isBusy.set(true);
    this.errorMessage.set('');
    request.subscribe({
      next: async (value) => {
        await onSuccess(value);
        this.isBusy.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.isBusy.set(false);
        this.errorMessage.set(readApiError(error, 'Something went wrong.'));
      },
    });
  }
}
