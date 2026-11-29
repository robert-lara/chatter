import { HttpErrorResponse } from '@angular/common/http';
import { DatePipe } from '@angular/common';
import { Component, OnInit, inject, signal } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { Router, RouterLink } from '@angular/router';
import { readApiError } from '../../../common/utils/read-api-error.util';
import { ChatSummary } from '../models/chat-summary.model';
import { ChatsService } from '../services/chats.service';

const MAXIMUM_TITLE_LENGTH = 200;

@Component({
  selector: 'app-chat-list-page',
  imports: [ReactiveFormsModule, RouterLink, DatePipe],
  templateUrl: './chat-list-page.component.html',
  styleUrl: './chat-list-page.component.css',
})
export class ChatListPageComponent implements OnInit {
  private readonly chatsService = inject(ChatsService);
  private readonly formBuilder = inject(FormBuilder);
  private readonly router = inject(Router);

  protected readonly chats = signal<ChatSummary[]>([]);
  protected readonly isLoading = signal(true);
  protected readonly errorMessage = signal('');
  protected readonly isCreating = signal(false);
  protected readonly editingId = signal<string | null>(null);

  protected readonly form = this.formBuilder.nonNullable.group({
    title: ['', [Validators.required, Validators.maxLength(MAXIMUM_TITLE_LENGTH)]],
  });
  protected readonly renameForm = this.formBuilder.nonNullable.group({
    title: ['', [Validators.required, Validators.maxLength(MAXIMUM_TITLE_LENGTH)]],
  });

  ngOnInit(): void {
    this.load();
  }

  protected load(): void {
    this.isLoading.set(true);
    this.errorMessage.set('');
    this.chatsService.listChats().subscribe({
      next: (chats) => {
        this.chats.set(chats);
        this.isLoading.set(false);
      },
      error: (error: HttpErrorResponse) => {
        this.isLoading.set(false);
        this.errorMessage.set(readApiError(error, 'Could not load your chats.'));
      },
    });
  }

  protected createChat(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.isCreating.set(true);
    this.errorMessage.set('');
    this.chatsService.createChat(this.form.getRawValue()).subscribe({
      next: (response) => this.router.navigate(['/chats', response.id]),
      error: (error: HttpErrorResponse) => {
        this.isCreating.set(false);
        this.errorMessage.set(readApiError(error, 'Could not create the chat.'));
      },
    });
  }

  protected startRename(chat: ChatSummary): void {
    this.renameForm.setValue({ title: chat.title });
    this.editingId.set(chat.id);
  }

  protected cancelRename(): void {
    this.editingId.set(null);
  }

  protected saveRename(chat: ChatSummary): void {
    if (this.renameForm.invalid) {
      this.renameForm.markAllAsTouched();
      return;
    }

    const title = this.renameForm.getRawValue().title.trim();
    this.errorMessage.set('');
    this.chatsService.renameChat(chat.id, title).subscribe({
      next: () => {
        this.chats.update((chats) => chats.map((item) => (item.id === chat.id ? { ...item, title } : item)));
        this.editingId.set(null);
      },
      error: (error: HttpErrorResponse) => this.errorMessage.set(readApiError(error, 'Could not rename the chat.')),
    });
  }

  protected remove(chat: ChatSummary): void {
    if (!window.confirm(`Delete "${chat.title}" and everything in it? This cannot be undone.`)) {
      return;
    }

    this.errorMessage.set('');
    this.chatsService.deleteChat(chat.id).subscribe({
      next: () => this.chats.update((chats) => chats.filter((item) => item.id !== chat.id)),
      error: (error: HttpErrorResponse) => this.errorMessage.set(readApiError(error, 'Could not delete the chat.')),
    });
  }
}
