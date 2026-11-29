import { Message } from './message.model';

export interface SendMessageResponse {
  userMessage: Message;
  replyMessage: Message;
}
