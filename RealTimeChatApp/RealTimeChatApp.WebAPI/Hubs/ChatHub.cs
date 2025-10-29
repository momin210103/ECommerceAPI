using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;
using RealTimeChatApp.Application.Interfaces;

namespace RealTimeChatApp.WebAPI.Hubs
{
    [Authorize]
    public class ChatHub:Hub
    {
        private readonly IChatService _chatService;
        public ChatHub(IChatService chatService) 
        {
            _chatService = chatService;

        }
        public async Task SendMessage(string receiverId, string message)
        {
            var senderId = Context.UserIdentifier!;
            var chat = await _chatService.SaveMessageAsync(senderId, receiverId, message);
            await Clients.User(receiverId)
                .SendAsync("ReceiveMessage", chat.SenderId, chat.Message, chat.SentAt);

        }
        public async Task Typing(string receiverId)
        {
            var senderId = Context.UserIdentifier!;
            await Clients.User(receiverId).SendAsync("UserTyping", senderId);
        }
    }
}
