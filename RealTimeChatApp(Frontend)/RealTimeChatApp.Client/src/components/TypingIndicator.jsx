export default function TypingIndicator({ isTyping }) {
  if (!isTyping) return null;
  return (
    <div className="p-2 text-gray-500 text-sm italic">
      Someone is typing...
    </div>
  );
}
