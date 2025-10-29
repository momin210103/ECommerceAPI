import { useState, useRef, useEffect } from "react";
import { useSignalR } from "../hook/UseSignalR.jsx";
import { useAuth } from "../context/AuthContext.jsx";
import MessageBubble from "./MessageBubble.jsx";
import ChatInput from "./ChatInput.jsx";
import TypingIndicator from "./TypingIndicator.jsx";

export default function ChatWindow({ receiverId }) {
  const { user, token } = useAuth();
  const { messages, sendMessage, typing } = useSignalR(token, user?.id);
  const [isTyping, setIsTyping] = useState(false);
  const messagesEndRef = useRef(null);

  // Auto-scroll to bottom
  useEffect(() => {
    messagesEndRef.current?.scrollIntoView({ behavior: "smooth" });
  }, [messages]);

  const handleSend = (msg) => {
    sendMessage(receiverId, msg);
  };

  const handleTyping = () => {
    typing(receiverId);
  };

  return (
    <div className="h-screen flex flex-col bg-gray-50">
      <header className="bg-white shadow p-4 flex items-center justify-between">
        <h2 className="font-bold text-lg">{receiverId}</h2>
      </header>
      <div className="flex-1 overflow-y-auto p-4 space-y-2">
        {messages.map((msg, i) => (
          <MessageBubble key={i} msg={msg} isOwn={msg.senderId === user.id} />
        ))}
        <div ref={messagesEndRef}></div>
      </div>
      <TypingIndicator isTyping={isTyping} />
      <ChatInput onSend={handleSend} onTyping={handleTyping} />
    </div>
  );
}
