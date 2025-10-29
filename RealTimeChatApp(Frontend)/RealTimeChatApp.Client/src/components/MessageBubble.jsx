export default function MessageBubble({ msg, isOwn }) {
  return (
    <div className={`flex ${isOwn ? "justify-end" : "justify-start"}`}>
      <div className={`p-3 rounded-xl max-w-xs ${isOwn ? "bg-blue-500 text-white" : "bg-gray-200 text-gray-900"}`}>
        <p>{msg.message}</p>
        <span className="text-xs text-gray-500 block mt-1">{new Date(msg.sentAt).toLocaleTimeString()}</span>
      </div>
    </div>
  );
}
