using RealTimeChatApp.Domain.Entities;

namespace RealTimeChatApp.Application.Interfaces
{
    public interface IChatRepository
    {
        Task AddMessageAsync(ChatMessage message);
        Task<List<ChatMessage>> GetConversationAsync(string userId, string receiverId);
    }
}
