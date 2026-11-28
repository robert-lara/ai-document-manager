import { AssistantSource } from './assistant-source.model';
import { ChatRole } from './chat-role.enum';

export interface ChatMessage {
  role: ChatRole;
  content: string;
  sources: AssistantSource[];
}
