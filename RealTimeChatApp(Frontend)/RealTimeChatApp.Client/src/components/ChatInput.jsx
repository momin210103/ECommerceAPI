import { useState } from "react";

export default function ChatInput({ onSend, onTyping }) {
  const [input, setInput] = useState("");

  const handleSend = () => {
    if (!input) return;
    onSend(input);
    setInput("");
  };

  return (
    <div className="flex p-4 border-t bg-white">
      <input
        type="text"
        placeholder="Type a message..."
        className="flex-1 border rounded-xl p-3 mr-2 focus:outline-none focus:ring-2 focus:ring-blue-400"
        value={input}
        onChange={(e) => { setInput(e.target.value); onTyping(); }}
        onKeyDown={(e) => e.key === "Enter" && handleSend()}
      />
      <button className="bg-blue-500 text-white px-4 py-2 rounded-xl hover:bg-blue-600" onClick={handleSend}>
        Send
      </button>
    </div>
  );
}
