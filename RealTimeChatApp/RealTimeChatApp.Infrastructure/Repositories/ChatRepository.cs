using Microsoft.EntityFrameworkCore;
using RealTimeChatApp.Application.Interfaces;
using RealTimeChatApp.Domain.Entities;
using RealTimeChatApp.Infrastructure.Data;

namespace RealTimeChatApp.Infrastructure.Repositories
{
    public class ChatRepository: IChatRepository
    {
        private readonly AppDbContext _context;

        public ChatRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task AddMessageAsync(ChatMessage message)
        {
            _context.ChatMessages.Add(message);
            await _context.SaveChangesAsync();
        }

        public async Task<List<ChatMessage>> GetConversationAsync(string userId, string receiverId)
        {
            return await _context.ChatMessages.Where(m => (m.SenderId == userId && m.ReceiverId == receiverId) || (m.SenderId == receiverId && m.ReceiverId == userId))
                .OrderBy(m => m.SentAt)
                .ToListAsync();
        }
    }
}
