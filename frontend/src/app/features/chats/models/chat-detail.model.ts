import { Message } from './message.model';

export interface ChatDetail {
  id: string;
  title: string;
  createdAtUtc: string;
  useHistory: boolean;
  messages: Message[];
}
