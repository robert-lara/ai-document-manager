import { AssistantSource } from './assistant-source.model';

export interface AssistantAnswer {
  answer: string;
  sources: AssistantSource[];
}
