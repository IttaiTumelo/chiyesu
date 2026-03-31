import { useState, useRef, useEffect, useCallback } from "react";
import type { ChatMessage } from "../types/chat";
import { sendMessage } from "../services/api";
import MessageBubble from "./MessageBubble";
import ChatInput from "./ChatInput";
import SuggestedQuestions from "./SuggestedQuestions";
import Disclaimer from "./Disclaimer";

const WELCOME_MESSAGE: ChatMessage = {
  id: "welcome",
  role: "assistant",
  content:
    "Hi there! I'm the CBU Student Assistant, here to help first-year SICT students.\n\nI can help with:\n\n• **Courses** — selection, credits, registration\n• **Exams** — guidelines, supplementary exams\n• **Academic progression** — GPA, probation, calendar\n• **Registration** — procedures, documents, deadlines\n• **Tuition fees** — payments, scholarships, deadlines\n• **Accommodation** — on-campus, off-campus, policies\n\nWhat would you like to know?",
  agent: "fallback",
  timestamp: new Date().toISOString(),
};

function generateId(): string {
  return Date.now().toString(36) + Math.random().toString(36).slice(2);
}

export default function ChatWindow() {
  const [messages, setMessages] = useState<ChatMessage[]>([WELCOME_MESSAGE]);
  const [isLoading, setIsLoading] = useState(false);
  const [sessionId] = useState(() => generateId());
  const messagesEndRef = useRef<HTMLDivElement>(null);

  const scrollToBottom = useCallback(() => {
    messagesEndRef.current?.scrollIntoView({ behavior: "smooth" });
  }, []);

  useEffect(() => {
    scrollToBottom();
  }, [messages, scrollToBottom]);

  const handleSend = async (content: string) => {
    const userMessage: ChatMessage = {
      id: generateId(),
      role: "user",
      content,
      timestamp: new Date().toISOString(),
    };

    setMessages((prev) => [...prev, userMessage]);
    setIsLoading(true);

    try {
      const response = await sendMessage({ message: content, sessionId });

      const assistantMessage: ChatMessage = {
        id: generateId(),
        role: "assistant",
        content: response.message,
        agent: response.agent,
        intent: response.intent,
        timestamp: response.timestamp,
      };

      setMessages((prev) => [...prev, assistantMessage]);
    } catch {
      const errorMessage: ChatMessage = {
        id: generateId(),
        role: "assistant",
        content:
          "I'm having trouble connecting right now. Please try again in a moment.",
        agent: "fallback",
        timestamp: new Date().toISOString(),
      };

      setMessages((prev) => [...prev, errorMessage]);
    } finally {
      setIsLoading(false);
    }
  };

  const showSuggestions = messages.length <= 1;

  return (
    <div className="chat-window">
      <div className="chat-header">
        <div className="header-content">
          <div className="header-logo">🎓</div>
          <div className="header-text">
            <h1>CBU Student Assistant</h1>
            <p>AI-powered help for SICT students</p>
          </div>
        </div>
        <div className="header-status">
          <span className="status-dot" />
          Online
        </div>
      </div>

      <Disclaimer />

      <div className="messages-container">
        {messages.map((msg) => (
          <MessageBubble key={msg.id} message={msg} />
        ))}
        {isLoading && (
          <div className="message-row assistant">
            <div className="avatar assistant-avatar">
              <span>✦</span>
            </div>
            <div className="message-bubble assistant-bubble typing-indicator">
              <span className="dot" />
              <span className="dot" />
              <span className="dot" />
            </div>
          </div>
        )}
        <div ref={messagesEndRef} />
      </div>

      {showSuggestions && <SuggestedQuestions onSelect={handleSend} />}

      <ChatInput onSend={handleSend} disabled={isLoading} />
    </div>
  );
}
