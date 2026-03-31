import type { ChatMessage } from "../types/chat";

interface Props {
  message: ChatMessage;
}

function getAgentLabel(agent?: string): string | null {
  switch (agent) {
    case "academic":
      return "Academic Advisor";
    case "administrative":
      return "Admin Assistant";
    default:
      return null;
  }
}

export default function MessageBubble({ message }: Props) {
  const isUser = message.role === "user";
  const agentLabel = !isUser ? getAgentLabel(message.agent) : null;

  return (
    <div className={`message-row ${isUser ? "user" : "assistant"}`}>
      {!isUser && (
        <div className="avatar assistant-avatar">
          <span>✦</span>
        </div>
      )}
      <div
        className={`message-bubble ${isUser ? "user-bubble" : "assistant-bubble"}`}
      >
        {agentLabel && <div className="agent-label">{agentLabel}</div>}
        <div className="message-content">
          {message.content.split("\n").map((line, i) => (
            <p key={i}>
              {line.split(/(\*\*.*?\*\*)/).map((part, j) =>
                part.startsWith("**") && part.endsWith("**") ? (
                  <strong key={j}>{part.slice(2, -2)}</strong>
                ) : (
                  <span key={j}>{part}</span>
                )
              )}
            </p>
          ))}
        </div>
        <div className="message-time">
          {new Date(message.timestamp).toLocaleTimeString([], {
            hour: "2-digit",
            minute: "2-digit",
          })}
        </div>
      </div>
      {isUser && (
        <div className="avatar user-avatar">
          <span>You</span>
        </div>
      )}
    </div>
  );
}
