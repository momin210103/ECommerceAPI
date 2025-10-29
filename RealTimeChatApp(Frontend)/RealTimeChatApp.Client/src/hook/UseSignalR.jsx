import { useEffect, useState, useRef } from "react";
import * as signalR from "@microsoft/signalr";

export const useSignalR = (token, userId) => {
  const [messages, setMessages] = useState([]);
  const connectionRef = useRef(null);

  useEffect(() => {
    if (!token) return;

    const connection = new signalR.HubConnectionBuilder()
      .withUrl("https://localhost:5001/hubs/chat", {
        accessTokenFactory: () => token,
      })
      .withAutomaticReconnect()
      .build();

    connection.on("ReceiveMessage", (senderId, message, sentAt) => {
      setMessages((prev) => [...prev, { senderId, message, sentAt }]);
    });

    connection.on("UserTyping", (senderId) => {
      console.log(`${senderId} is typing...`);
    });

    connection.start().then(() => console.log("Connected to SignalR Hub"));
    connectionRef.current = connection;

    return () => connection.stop();
  }, [token]);

  const sendMessage = (receiverId, message) => {
    connectionRef.current?.invoke("SendMessage", receiverId, message);
  };

  const typing = (receiverId) => {
    connectionRef.current?.invoke("Typing", receiverId);
  };

  return { messages, sendMessage, typing };
};
