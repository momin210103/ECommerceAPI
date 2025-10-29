

using RealTimeChatApp.Application.Interfaces;
using RealTimeChatApp.Domain.Entities;

namespace RealTimeChatApp.Application.Services
{
    public class ChatService: IChatService
    {
        private readonly IChatRepository _repository;

        public ChatService(IChatRepository repository)
        {
            _repository = repository;
        }

        public async Task<List<ChatMessage>> GetConversationAsync(string userId, string receiverId)
        {
            return await _repository.GetConversationAsync(userId, receiverId);
        }

        public async Task<ChatMessage> SaveMessageAsync(string senderId, string receiverId, string message)
        {
            var chatMessage = new ChatMessage
            {
                SenderId = senderId,
                ReceiverId = receiverId,
                Message = message,
                SentAt = DateTime.UtcNow
            };
            await _repository.AddMessageAsync(chatMessage);
            return chatMessage;
        }
    }
}
