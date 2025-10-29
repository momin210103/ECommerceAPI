using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using RealTimeChatApp.Application.Interfaces;
using RealTimeChatApp.Domain.Entities;

namespace RealTimeChatApp.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChatController: ControllerBase
    {
        private readonly IChatService _chatService;
        public ChatController(IChatService chatService) => _chatService = chatService;

        [HttpGet("{receiverId}")]
        public async Task<IActionResult> GetConversation(string receiverId)
        {
            var userId = User.FindFirst("sub")?.Value ?? "";
            var messages = await _chatService.GetConversationAsync(userId, receiverId);
            return Ok(messages);
        }
        [HttpPost("test-end")]
        public async Task<IActionResult> TestSend([FromBody] ChatMessage message)
        {
            await _chatService.SaveMessageAsync(message.SenderId, message.ReceiverId, message.Message);
            return Ok("Message saved successfully!");
        }
    }
}
