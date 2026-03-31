export interface ChatMessage {
  id: string;
  role: "user" | "assistant";
  content: string;
  agent?: string;
  intent?: string;
  timestamp: string;
}

export interface ChatRequest {
  message: string;
  sessionId: string;
}

export interface ChatResponse {
  message: string;
  agent: string;
  intent: string;
  sessionId: string;
  timestamp: string;
}
