import { HttpErrorResponse } from '@angular/common/http';
import { Component, ElementRef, OnInit, inject, input, signal, viewChild } from '@angular/core';
import { FormBuilder, ReactiveFormsModule, Validators } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { readApiError } from '../../../common/utils/read-api-error.util';
import { ChatDetail } from '../models/chat-detail.model';
import { ChatsService } from '../services/chats.service';

const SCROLL_DELAY_MILLISECONDS = 0;

@Component({
  selector: 'app-chat-page',
  imports: [RouterLink, ReactiveFormsModule],
  templateUrl: './chat-page.component.html',
  styleUrl: './chat-page.component.css',
})
export class ChatPageComponent implements OnInit {
  private readonly chatsService = inject(ChatsService);
  private readonly formBuilder = inject(FormBuilder);
  private readonly thread = viewChild<ElementRef<HTMLElement>>('thread');

  readonly chatId = input.required<string>();

  protected readonly chat = signal<ChatDetail | null>(null);
  protected readonly isLoading = signal(true);
  protected readonly errorMessage = signal('');
  protected readonly isSending = signal(false);

  protected readonly form = this.formBuilder.nonNullable.group({
    content: ['', Validators.required],
  });

  ngOnInit(): void {
    this.load();
  }

  protected load(): void {
    this.isLoading.set(true);
    this.errorMessage.set('');
    this.chatsService.getChat(this.chatId()).subscribe({
      next: (chat) => {
        this.chat.set(chat);
        this.isLoading.set(false);
        this.scrollToEnd();
      },
      error: (error: HttpErrorResponse) => {
        this.isLoading.set(false);
        this.errorMessage.set(readApiError(error, 'Could not load this chat.'));
      },
    });
  }

  protected send(): void {
    const content = this.form.controls.content.value.trim();
    const currentChat = this.chat();

    if (content.length === 0 || currentChat === null || this.isSending()) {
      return;
    }

    this.isSending.set(true);
    this.errorMessage.set('');
    this.chatsService.sendMessage(this.chatId(), { content }).subscribe({
      next: (response) => {
        this.chat.set({
          ...currentChat,
          messages: [...currentChat.messages, response.userMessage, response.replyMessage],
        });
        this.form.reset();
        this.isSending.set(false);
        this.scrollToEnd();
      },
      error: (error: HttpErrorResponse) => {
        this.errorMessage.set(readApiError(error, 'Could not send the message. Your text is still here, so you can try again.'));
        this.isSending.set(false);
      },
    });
  }

  protected toggleHistory(useHistory: boolean): void {
    const currentChat = this.chat();

    if (currentChat === null) {
      return;
    }

    this.chat.set({ ...currentChat, useHistory });
    this.chatsService.setHistory(this.chatId(), useHistory).subscribe({
      error: () => {
        this.chat.set({ ...currentChat, useHistory: !useHistory });
        this.errorMessage.set('Could not change that setting.');
      },
    });
  }

  protected sendOnEnter(event: KeyboardEvent): void {
    if (event.shiftKey) {
      return;
    }

    event.preventDefault();
    this.send();
  }

  private scrollToEnd(): void {
    setTimeout(
      () => this.thread()?.nativeElement.lastElementChild?.scrollIntoView?.({ block: 'end' }),
      SCROLL_DELAY_MILLISECONDS,
    );
  }
}
