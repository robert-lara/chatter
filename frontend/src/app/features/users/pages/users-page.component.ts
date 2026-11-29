import { HttpErrorResponse } from '@angular/common/http';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { User } from '../../../common/models/user.model';
import { UserRole } from '../../../common/models/user-role.model';
import { AuthService } from '../../../common/services/auth.service';
import { readApiError } from '../../../common/utils/read-api-error.util';
import { UsersService } from '../services/users.service';

@Component({
  selector: 'app-users-page',
  imports: [ReactiveFormsModule],
  templateUrl: './users-page.component.html',
  styleUrl: './users-page.component.css',
})
export class UsersPageComponent implements OnInit {
  private readonly usersService = inject(UsersService);
  private readonly authService = inject(AuthService);
  private readonly formBuilder = inject(FormBuilder);

  protected readonly users = signal<User[]>([]);
  protected readonly isLoading = signal(true);
  protected readonly errorMessage = signal('');
  protected readonly inviteLink = signal('');
  protected readonly isInviting = signal(false);
  protected readonly currentUserId = () => this.authService.user()?.id;

  protected readonly form = this.formBuilder.nonNullable.group({
    email: ['', [Validators.required, Validators.email]],
    role: ['Member' as UserRole],
  });

  ngOnInit(): void {
    this.reload();
  }

  protected invite(): void {
    if (this.form.invalid || this.isInviting()) {
      return;
    }

    this.isInviting.set(true);
    this.errorMessage.set('');
    this.inviteLink.set('');
    this.usersService.invite(this.form.getRawValue()).subscribe({
      next: (link) => {
        this.inviteLink.set(`${window.location.origin}/invite/${link.token}`);
        this.form.controls.email.reset('');
        this.isInviting.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.isInviting.set(false);
        this.errorMessage.set(readApiError(error, 'Could not create the invitation.'));
      },
    });
  }

  protected changeRole(user: User, role: string): void {
    this.apply(this.usersService.changeRole(user.id, role as UserRole), user);
  }

  protected toggleActive(user: User): void {
    this.apply(this.usersService.setActive(user.id, !user.isActive), user);
  }

  private apply(change: ReturnType<UsersService['setActive']>, user: User): void {
    this.errorMessage.set('');
    change.subscribe({
      next: () => this.reload(),
      error: (error: HttpErrorResponse) => {
        this.errorMessage.set(readApiError(error, `Could not update ${user.email}.`));
        this.reload();
      },
    });
  }

  private reload(): void {
    this.usersService.listUsers().subscribe({
      next: (users) => {
        this.users.set(users);
        this.isLoading.set(false);
      },
      error: () => {
        this.isLoading.set(false);
        this.errorMessage.set('Could not load users.');
      },
    });
  }
}
