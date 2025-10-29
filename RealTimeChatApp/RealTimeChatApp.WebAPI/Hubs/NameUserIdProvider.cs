using Microsoft.AspNetCore.SignalR;
using System.Security.Claims;

namespace RealTimeChatApp.WebAPI.Hubs
{
    public class NameUserIdProvider:IUserIdProvider
    {
        public string? GetUserId(HubConnectionContext connection)
        {
            // Prefer 'sub' then NameIdentifier
            return connection.User?.FindFirst("sub")?.Value ?? connection.User?.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }

    }
}
