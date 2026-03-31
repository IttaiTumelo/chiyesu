const suggestions = [
  "What courses do first-year SICT students take?",
  "How do I register as a new student?",
  "How much are the tuition fees?",
  "How do I apply for accommodation?",
  "What are the exam guidelines?",
  "Are there scholarships available?",
];

interface Props {
  onSelect: (question: string) => void;
}

export default function SuggestedQuestions({ onSelect }: Props) {
  return (
    <div className="suggested-questions">
      <p className="suggestions-label">Suggested</p>
      <div className="suggestions-grid">
        {suggestions.map((q) => (
          <button
            key={q}
            className="suggestion-chip"
            onClick={() => onSelect(q)}
          >
            {q}
          </button>
        ))}
      </div>
    </div>
  );
}
