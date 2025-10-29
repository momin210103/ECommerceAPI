using RealTimeChatApp.Domain.Entities;

namespace RealTimeChatApp.Application.Interfaces
{
    public interface IChatService
    {
        Task<ChatMessage> SaveMessageAsync(string senderId, string receiverId, string message);
        Task<List<ChatMessage>> GetConversationAsync(string userId, string receiverId);
    }
}
